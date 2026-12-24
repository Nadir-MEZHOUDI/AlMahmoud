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

## 2. Set the secrets

No password is stored in the repository. Put them in `/opt/AlMahmoude/.env`
(compose auto-loads it; readable by `root` and the deploy user only):

```env
ALMAHMOUD_DB_PASSWORD=...
# Only needed when the admin account does not exist yet:
ALMAHMOUD_ADMIN_PASSWORD=...
```

The app connects as `almahmoud_app`, which owns only the `almahmoud` database.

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
# Map for the WebSocket Upgrade header used by Blazor Server.
map $http_upgrade $connection_upgrade {
    default upgrade;
    ''      close;
}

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

    # ---- Long-lived Cache-Control for the bulky files and the woff2 fonts.
    # Kestrel already attaches these headers (see the middleware in
    # Program.cs); we restate them at the edge so they survive Nginx
    # buffering on slow clients.
    location /files/ {
        proxy_pass http://127.0.0.1:8088;
        proxy_set_header Host $host;
        proxy_buffering off;
        expires 30d;
        add_header Cache-Control "public, max-age=2592000, immutable";
        add_header X-Content-Type-Options nosniff;
    }

    location /fonts/ {
        proxy_pass http://127.0.0.1:8088;
        proxy_set_header Host $host;
        expires 30d;
        add_header Cache-Control "public, max-age=2592000, immutable";
        add_header Access-Control-Allow-Origin "*";
    }

    # ---- Everything else: proxy to the Blazor app ----
    # Blazor Server: long-lived WebSocket + large antiforgery headers.
    location / {
        proxy_pass http://127.0.0.1:8088;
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
    }
}
```

### Optional: enable Brotli at the edge

The app already compresses dynamic responses with Brotli (`Fastest` level,
see Program.cs). To also compress the static PDFs on the edge:

```bash
# Ubuntu/Debian
sudo apt install nginx-module-brotli
echo 'load_module modules/ngx_http_brotli_filter_module.so;' \
    | sudo tee /etc/nginx/modules-enabled/50-mod-brotli.conf

# In the http {} block of /etc/nginx/nginx.conf:
#   brotli on;
#   brotli_comp_level 5;
#   brotli_types application/json application/xml text/plain text/css application/javascript application/pdf;
```

Then `sudo nginx -t && sudo systemctl reload nginx`. Brotli typically cuts
HTML/CSS/JS payloads ~25% more than gzip.

### Optional: serve `/files/*.pdf` directly from disk

If the VPS has spare disk and you want the 39 MB translation PDF to bypass
Kestrel entirely, copy `wwwroot/files/` out of the container at deploy and
serve from Nginx:

```nginx
location /files/ {
    alias /var/lib/almahmoud/files/;
    autoindex off;
    expires 30d;
    add_header Cache-Control "public, max-age=2592000, immutable";
    add_header X-Content-Type-Options nosniff;
    try_files $uri $uri/ =404;
}
```

Then in `DeployToVPS.yml` add a step after `docker compose up -d`:

```bash
docker cp almahmoud-web-app:/app/wwwroot/files/. /var/lib/almahmoud/files/
docker cp almahmoud-web-app:/app/wwwroot/fonts/. /var/lib/almahmoud/fonts/
sudo chown -R www-data:www-data /var/lib/almahmoud
```

The proxy-based config above is the default and is sufficient for the
expected traffic.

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
| `vps-ssh`    | SSH             | deploy job to the VPS (user `nadir`, key) |

Trigger: push to `master` → `BuildAndPush` (builds + pushes to
`ghcr.io/nadir-mezhoudi/almahmoud-web`) → `Deploy` (SSH, `docker compose pull && up -d`).

Rollback: re-run the pipeline with an older `Build.BuildNumber`, or SSH in
and `docker compose pull ghcr.io/nadir-mezhoudi/almahmoud-web:<sha>`.