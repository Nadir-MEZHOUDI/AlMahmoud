# Deploying AlMahmoude to a VPS

End-to-end recipe: from a fresh Ubuntu VPS to a publicly-served Blazor Server
site running behind Nginx + Let's Encrypt, with automatic deploys from `master`.

## 0. Architecture

```
                                ┌────────────────────────────┐
        TLS 443 ──► Nginx  ──►  │ 127.0.0.1:5000 → web:8080  │  (Blazor Server, Kestrel)
                                │                            │
                                │        almahmoud-net       │
                                └────────────────────────────┘
                                              │
                                              ▼
                                ┌────────────────────────────┐
                                │  db:5432 (Postgres 16)     │  no host port mapping
                                │  volume: almahmoud-pgdata  │
                                └────────────────────────────┘
```

- `web` is published to **GitHub Container Registry** (`ghcr.io/<owner>/AlMahmoude`).
- `db` is built locally on the VPS from `postgres:16-alpine`.
- Only Nginx (host) is exposed to the internet. Containers share `almahmoud-net`
  (an *external* Docker network), so you can attach other things (e.g. a static
  site, an analytics sidecar) later without rebuilding.

## 1. One-time VPS setup

Tested on **Ubuntu 24.04 LTS**, but any systemd distro works.

### 1.1 Install Docker

```bash
# Add Docker's official GPG key and repo, then install.
sudo apt update
sudo apt install -y ca-certificates curl gnupg
sudo install -m 0755 -d /etc/apt/keyrings
curl -fsSL https://download.docker.com/linux/ubuntu/gpg \
  | sudo gpg --dearmor -o /etc/apt/keyrings/docker.gpg
sudo chmod a+r /etc/apt/keyrings/docker.gpg
echo \
  "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.gpg] \
   https://download.docker.com/linux/ubuntu \
   $(. /etc/os-release && echo "$VERSION_CODENAME") stable" \
  | sudo tee /etc/apt/sources.list.d/docker.list >/dev/null
sudo apt update
sudo apt install -y docker-ce docker-ce-cli containerd.io docker-compose-plugin
sudo usermod -aG docker $USER
# log out and back in
```

### 1.2 Create the deploy user and directory

```bash
sudo useradd -m -s /bin/bash deploy
sudo mkdir -p /opt/almahmoud
sudo chown deploy:deploy /opt/almahmoud
```

### 1.3 Create the external network

```bash
sudo docker network create almahmoud-net
```

### 1.4 Lay down `.env.production`

```bash
sudo -u deploy tee /opt/almahmoud/.env.production >/dev/null <<'EOF'
POSTGRES_DB=almahmoud
POSTGRES_USER=almahmoud
POSTGRES_PASSWORD=<long-random>
IMAGE_TAG=latest
GITHUB_REPOSITORY=<gh-user>/AlMahmoude
ADMIN_EMAIL=admin@example.com
ADMIN_PASSWORD=<strong-password>
EOF
sudo chmod 600 /opt/almahmoud/.env.production
```

The compose file on the host expects this file **next to** `docker-compose.yml`.

### 1.5 Pull the deploy artefacts onto the host

From the repo, copy (or `git clone`) only the deploy files. They are tiny:

```bash
rsync -av docker-compose.yml .env.production deploy@<vps>:/opt/almahmoud/
```

> The VPS doesn't need `Dockerfile` or the source tree — CI pushes the image.

## 2. GitHub repository configuration

### 2.1 Make the image package public (optional, but avoids auth hassles)

`ghcr.io/<owner>/AlMahmoude` defaults to private. Either:
- Settings → Packages → `AlMahmoude` → Package settings → Change visibility → Public
- OR log the VPS into GHCR once: `docker login ghcr.io -u <gh-user>` with a PAT.

### 2.2 Add the secrets the deploy workflow needs

Repo → Settings → Secrets and variables → Actions → **New repository secret**:

| Secret           | Value                                                       |
| ---------------- | ----------------------------------------------------------- |
| `VPS_HOST`       | e.g. `almahmoud.example.com`                                |
| `VPS_USER`       | `deploy`                                                    |
| `VPS_SSH_KEY`    | private key (no passphrase recommended)                     |
| `VPS_DEPLOY_DIR` | `/opt/almahmoud`                                            |
| `VPS_IMAGE_TAG`  | `latest` (the workflow overrides this from inputs / sha)    |

### 2.3 (Optional) restrict who can trigger a deploy

The `production` environment can require manual approval. Settings →
Environments → New environment → `production` → Required reviewers.

## 3. Nginx + TLS

This site is a Blazor Server app, which means WebSocket connections on
`/_blazor` need to be proxied correctly. The two map blocks below cover that.

### 3.1 Install Nginx + Certbot

```bash
sudo apt install -y nginx certbot python3-certbot-nginx
sudo systemctl enable --now nginx
```

### 3.2 `/etc/nginx/sites-available/almahmoud`

```nginx
# WebSocket upgrade map — required for Blazor Server's persistent circuit.
map $http_upgrade $connection_upgrade {
    default upgrade;
    ''      close;
}

server {
    listen 80;
    listen [::]:80;
    server_name almahmoud.example.com;

    # Certbot will rewrite this block to listen 443 ssl http2.
    location /.well-known/acme-challenge/ {
        root /var/www/html;
    }
    location / {
        return 301 https://$host$request_uri;
    }
}

server {
    listen 443 ssl http2;
    listen [::]:443 ssl http2;
    server_name almahmoud.example.com;

    ssl_certificate     /etc/letsencrypt/live/almahmoud.example.com/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/almahmoud.example.com/privkey.pem;
    ssl_protocols TLSv1.2 TLSv1.3;
    ssl_prefer_server_ciphers off;
    ssl_session_cache shared:SSL:10m;
    ssl_session_timeout 1d;

    # Blazor Server needs long-lived connections and large headers (antiforgery).
    proxy_http_version 1.1;
    proxy_set_header   Host              $host;
    proxy_set_header   X-Real-IP         $remote_addr;
    proxy_set_header   X-Forwarded-For   $proxy_add_x_forwarded_for;
    proxy_set_header   X-Forwarded-Proto $scheme;
    proxy_set_header   Upgrade           $http_upgrade;
    proxy_set_header   Connection        $connection_upgrade;
    proxy_read_timeout 3600s;
    proxy_send_timeout 3600s;
    client_max_body_size 25m;

    location / {
        proxy_pass http://127.0.0.1:5000;
    }
}
```

Enable and request the certificate:

```bash
sudo ln -s /etc/nginx/sites-available/almahmoud /etc/nginx/sites-enabled/almahmoud
sudo nginx -t
sudo certbot --nginx -d almahmoud.example.com
sudo systemctl reload nginx
```

Certbot installs a systemd timer that renews the certificate automatically.

## 4. First deploy

```bash
# On the VPS, as `deploy`:
cd /opt/almahmoud
docker compose -f docker-compose.yml pull
docker compose -f docker-compose.yml up -d
docker compose -f docker-compose.yml ps
docker compose -f docker-compose.yml logs -f web
```

After the first run, sign in at `https://<host>/admin/login` with the
`ADMIN_EMAIL` / `ADMIN_PASSWORD` from `.env.production`.

## 5. Going forward

Every push to `main`:

1. `build-and-push.yml` builds the image and pushes `latest` (plus the sha tag).
2. `deploy-vps.yml` runs, SSHes into the VPS, pulls the new image, and
   recreates only the `web` container. Postgres is untouched.

Rollbacks: in the GitHub Actions tab, choose **Run workflow** on
`deploy-vps.yml` and pass the previous tag (or sha) as `image_tag`.

## 6. Backup

```bash
# Logical dump (run from the host)
docker compose -f /opt/almahmoud/docker-compose.yml exec -T db \
  pg_dump -U "$POSTGRES_USER" "$POSTGRES_DB" \
  | gzip > "/backup/almahmoud-$(date +%F).sql.gz"
```

Add a nightly cron for the `deploy` user:

```cron
30 3 * * * /usr/local/bin/almahmoud-backup.sh
```

## 7. Local dev with Docker

To mimic production locally (Postgres + app behind port 5000):

```bash
docker compose up --build
```

The override file at `docker-compose.override.yml` is picked up automatically
and rebuilds the image from source on each `up`. To run only the prod-shaped
stack without the override (the way the VPS runs it), use:

```bash
docker compose -f docker-compose.yml up -d
```

…which pulls a pre-built image instead of building. Locally that image won't
exist yet, so this command is mainly useful for verifying the prod compose file.
