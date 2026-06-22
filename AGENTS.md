# AGENTS.md — AlMahmoude repo

> Inherits the general stack rules from `D:\Projects\AGENTS.md`. This file covers only what is specific to this repo.
> Authoritative design/plan: `IMPLEMENTATION_PLAN.md` and `CLAUDE.md` — read before any structural change.

## What this is

Blazor Web App (.NET 10, **InteractiveServer**, started from `--empty` template) — an Arabic RTL biography site for Sheikh AlMahmoud. Two projects:

- `src/AlMahmoud.Web/` — Blazor UI. References `AlMahmoud.Data`.
- `src/AlMahmoud.Data/` — entities + `AppDbContext` + migrations only. **No business logic here.**

Current state: scaffolded shell (`Components/Pages`: Home, Error, NotFound; default `MainLayout`/`ReconnectModal`) + DB layer (`Message`, `Student` entities, `AppDbContext`). The `Features/`, Tailwind, Identity, and Admin work described in `IMPLEMENTATION_PLAN.md` §2–§10 are **not yet implemented** — don't assume they exist.

## High-signal commands

```powershell
# Build (also builds Tailwind via MSBuild BeforeTargets=Build)
dotnet build AlMahmoud.slnx

# Run dev
dotnet run --project src/AlMahmoud.Web

# Tailwind watch (dev)
src/AlMahmoud.Web/tools/tailwindcss.exe -i Styles/app.tailwind.css -o wwwroot/app.css --watch

# EF migrations (both flags required — startup-project is the Web app)
dotnet ef migrations add <Name> --project src/AlMahmoud.Data --startup-project src/AlMahmoud.Web
dotnet ef database update                 --project src/AlMahmoud.Data --startup-project src/AlMahmoud.Web
```

No `opencode.json` exists; `dotnet test` not configured (no test project). Lint/typecheck = `dotnet build`.

## Hard constraints (agent will get these wrong by default)

- **No `*.razor.css`, no inline `style="..."`.** All styling is centralized in `wwwroot/app.css` via `@layer components` semantic classes (`.section-card`, `.btn-primary`, `.para`, `.toc-link`…). `app.css` is a **build artifact** — edit `Styles/app.tailwind.css` and rebuild, never hand-edit `wwwroot/app.css`.
- **Tailwind v4 standalone CLI (no Node/npm).** Binary at `src/AlMahmoud.Web/tools/tailwindcss.exe`; MSBuild target invokes it on build. If the binary or `Styles/app.tailwind.css` is missing, build still succeeds silently but no CSS regenerates — verify the binary exists.
- **Services, not repositories.** Business logic in `*Service` classes.
- **Inject `IDbContextFactory<AppDbContext>`, not a scoped `AppDbContext`.** Blazor Server circuits are long-lived; a scoped context would be unsafe.
- **Provider-neutral entities.** No provider-specific SQL in `Entities/`. The SQLite (dev) ↔ PostgreSQL (prod) switch lives in `Program.cs` only. `ExtraJson` (string) becomes `jsonb` on PG via `.HasColumnType("jsonb")` guarded by the Npgsql provider check.
- **Vertical Slices.** Each feature self-contained under `Features/<Name>/` (Razor + models + service). Only truly shared code goes in `Shared/`. The Blazor router scans the whole assembly, so `@page "/foo"` inside `Features/` works regardless of folder location.
- **Admin pages carry `@attribute [Authorize(Roles = "Admin")]`.** No public user registration. One admin seeded at startup from `appsettings`/env vars (User Secrets locally) — never hardcode admin credentials.
- `<BlazorDisableThrowNavigationException>true</BlazorDisableThrowNavigationException>` is set in `AlMahmoud.Web.csproj` — don't "fix" it.

## Content — critical

Source material lives off-repo at:
`G:\المكتبة الاسلامية\الشيخ المحمود بن محمد الاغ الأنصاري`

- **Primary source of truth ( biography text):** `ترجمة-شيخي(1).docx` — its prose is **correct** (no OCR `ال`/`لا` errors). Copy biography text verbatim from this. All other biography copies are derived from it.
- **Structure reference only:** `ترجمة الشيخ\ترجمة_الشيخ_المحمود_كتاب_منسق.html` — 11-chapter layout with clear titles. Take **only chapter organization/titles** from it, **never the text** (its text is corrupted by OCR). Combine: HTML structure + docx text.
- Asaneed/books: `مرجع أسانيد وإجازات الشيخ المحمود\*.md`
- Ijaza PDFs: folders `نماذج إجازات`, `نماذج إجازات للاستلهام`
- Full download PDF: `ترجمة-الشيخ-المحمود*.pdf`

**Do not invent corrections for a scholar's biography.** Two items remain for human review only — do not auto-fix:
1. **Hijri dates** appear with scrambled digits even in the primary docx (e.g. «2631هـ»); they cannot be safely reversed automatically. Copy as-is and leave `// TODO: تدقيق التاريخ`.
2. **Chapter 10 poems (أراجيز)** are written in the docx as **two-column tables** (صدر/عجز) that interleave when extracted; reconstruct them manually from the docx (right column = first hemistich, left = second), preserving verse order.

Do not alter proper names or dates on your own initiative; do not rephrase a scholar's biography.

## Design tokens (manuscript palette)

`paper #f7f1e6` · `ink #23170f` · `brand #5a351f` · `brand-dark #332018` · `gold #c6a16b` · `gold-soft #d1b184` · `line #d9c29c`
Fonts: **Noto Sans Arabic** (body) · **Reem Kufi** (headings). Both loaded from Google Fonts CDN via `<link>` in `App.razor` (no self-hosted woff2). RTL is set in `App.razor` (`<html lang="ar" dir="rtl">`) and `@layer base`.

## Deployment

Same pattern as A3lam / HHAscenseurs / Modawana / SmartPharm — Azure DevOps
+ docker compose + nginx. `docs/DEPLOY.md` is the source of truth. Short version:

- `src/AlMahmoud.Web/Dockerfile` — multi-stage, downloads the **Linux x64 Tailwind v4 standalone CLI** from the official GitHub release (the binary committed at `src/AlMahmoud.Web/tools/tailwindcss.exe` is Windows-only).
- `docker-compose.yml` (root) — single `web` service on external network `shared-net`, port-mapped to `127.0.0.1:8088` for Nginx. Connection string points at the Postgres container running on `shared-net`.
- `docker-compose.override.yml` — local dev: `Development` environment, UserSecrets + ASP.NET dev cert bind-mounts.
- `docker-compose.dcproj` — Visual Studio Docker Compose project (matches sibling solutions).
- `DeployToVPS.yml` — Azure DevOps: `BuildAndPush` (build image → push to `ghcr.io/nadir-mezhoudi/almahmoud-web`) → `Deploy` (SSH to VPS, `docker compose pull && up -d`).
- Nginx on the host reverse-proxies `https://www.al-mahmoud.net` → `127.0.0.1:8084` with WebSocket `Upgrade/Connection` headers (required for Blazor Server).

Required Azure DevOps service connections: `ghcr-login` (Docker Registry) and `vps-ssh` (SSH). VPS deploy dir: `/opt/AlMahmoude`.

Switching to PG requires regenerating migrations for Npgsql (keep separate migration sets or start a clean PG migration).