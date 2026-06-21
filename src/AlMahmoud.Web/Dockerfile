# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release

# Tailwind v4 standalone CLI (linux-x64). The binary committed under tools/ is
# windows-x64.exe and won't run here; we fetch the matching Linux build from
# the latest official release instead. The CLI is a self-contained executable
# (no Node.js needed) — matches the standalone-Tailwind approach used by the
# other projects in this workspace.
RUN curl -sLO https://github.com/tailwindlabs/tailwindcss/releases/latest/download/tailwindcss-linux-x64 \
 && chmod +x tailwindcss-linux-x64 \
 && mv tailwindcss-linux-x64 /usr/local/bin/tailwindcss

WORKDIR /src

COPY ["src/AlMahmoud.Web/AlMahmoud.Web.csproj",   "src/AlMahmoud.Web/"]
COPY ["src/AlMahmoud.Data/AlMahmoud.Data.csproj", "src/AlMahmoud.Data/"]

RUN dotnet restore "src/AlMahmoud.Web/AlMahmoud.Web.csproj"

COPY . .

WORKDIR "/src/src/AlMahmoud.Web"
# Self-hosted Noto Arabic woff2 fonts. Mirrors scripts/download-fonts.ps1 but
# uses curl + bash (no PowerShell in this image). Files are git-ignored.
RUN mkdir -p wwwroot/fonts \
 && for prefix in NotoNaskhArabic NotoKufiArabic NotoNastaliqUrdu; do \
        css=$(curl -sL -A "Mozilla/5.0" "https://fonts.googleapis.com/css2?family=${prefix}:wght@400..700&display=swap"); \
        echo "$css" | awk 'BEGIN{RS="}"} /format\("woff2"\)/ {print}' \
            | grep -oE '/\* [a-z-]+ \*/[^{]*url\((https://fonts\.gstatic\.com/[^)]+)\)' \
            | while read -r block; do \
                subset=$(echo "$block" | grep -oE '/\* [a-z-]+ \*/' | head -1 | tr -d '/* '); \
                url=$(echo "$block" | grep -oE 'https://fonts\.gstatic\.com/[^)]+'); \
                case "$subset" in arabic|latin) \
                    curl -sL "$url" -o "wwwroot/fonts/${prefix}-${subset}.woff2"; \
                    echo "  fetched $prefix-$subset.woff2";; \
                esac; \
            done; \
    done

# Compile Tailwind v4 BEFORE dotnet publish so wwwroot/app.css is in the output.
RUN tailwindcss \
        -i Styles/app.tailwind.css \
        -o wwwroot/app.css \
        --minify

RUN dotnet publish "AlMahmoud.Web.csproj" \
        -c $BUILD_CONFIGURATION \
        -o /app/publish \
        /p:UseAppHost=false

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "AlMahmoud.Web.dll"]