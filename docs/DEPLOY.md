# Deploying AlMahmoude to the VPS

The VPS already has Docker, `shared-net`, the `postgres` container, and all
sibling projects (A3lam / Modawana / SmartPharm / StoreDz) running. AlMahmoude
joins the same `shared-net` and uses the same `postgres` host.

## 1. Lay down the compose file

On the **VPS** as `root`:

```bash
mkdir -p /opt/AlMahmoude
# then put docker-compose.yml from the repo root into /opt/AlMahmoude/
# (scp, copy/paste, or any transfer)
```

## 2. Set a real admin password

The default in `docker-compose.yml` (`ChangeMe123!`) is a placeholder. Put the
real one in `/opt/AlMahmoude/.env` (compose auto-loads it):

```env
Admin__Email=admin@al-mahmoud.net
Admin__Password=YourStrongPassword!
```

## 3. First pull + up

```bash
cd /opt/AlMahmoude
docker compose pull
docker compose up -d --remove-orphans
docker compose ps
docker compose logs -f web
```

## 4. Nginx for `www.al-mahmoud.net`

`/etc/nginx/sites-available/al-mahmoud.net`:

```nginx
server {
    listen 80;
    server_name www.al-mahmoud.net al-mahmoud.net;

    location /.well-known/acme-challenge/ { root /var/www/html; }
    location / { return 301 https://www.al-mahmoud.net$request_uri; }
}

server {
    listen 443 ssl http2;
    listen [::]:443 ssl http2;
    server_name www.al-mahmoud.net al-mahmoud.net;

    ssl_certificate     /etc/letsencrypt/live/www.al-mahmoud.net/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/www.al-mahmoud.net/privkey.pem;
    ssl_protocols TLSv1.2 TLSv1.3;
    ssl_prefer_server_ciphers off;

    # Blazor Server: long-lived WebSocket + large antiforgery headers.
    proxy_http_version 1.1;
    proxy_set_header Host              $host;
    proxy_set_header X-Real-IP         $remote_addr;
    proxy_set_header X-Forwarded-For   $proxy_add_x_forwarded_for;
    proxy_set_header X-Forwarded-Proto $scheme;
    proxy_set_header Upgrade           $http_upgrade;
    proxy_set_header Connection        $connection_upgrade;
    proxy_read_timeout 3600s;
    proxy_send_timeout 3600s;
    client_max_body_size 25m;

    location / { proxy_pass http://127.0.0.1:8088; }
}
```

```bash
sudo ln -s /etc/nginx/sites-available/al-mahmoud.net /etc/nginx/sites-enabled/
sudo nginx -t
sudo certbot --nginx -d www.al-mahmoud.net -d al-mahmoud.net
sudo systemctl reload nginx
```

## 5. Azure DevOps (`DeployToVPS.yml`)

Required service connections:

| Name         | Type            | Purpose                          |
| ------------ | --------------- | -------------------------------- |
| `ghcr-login` | Docker Registry | `docker login ghcr.io`           |
| `vps-ssh`    | SSH             | deploy job to the VPS            |

Trigger: push to `master` → `BuildAndPush` (builds + pushes to
`ghcr.io/nadir-mezhoudi/almahmoud-web`) → `Deploy` (SSH, `docker compose pull && up -d`).

Rollback: re-run the pipeline with an older `Build.BuildNumber`, or SSH in
and `docker compose pull ghcr.io/nadir-mezhoudi/almahmoud-web:<sha>`.