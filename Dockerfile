# syntax=docker/dockerfile:1.7
# ---------- base runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

# ---------- build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release

# Tailwind v4 standalone CLI — the binary committed under src/AlMahmoud.Web/tools/
# is windows-x64.exe and won't run here. Fetch the linux-x64 build from the latest
# official release (a self-contained executable, ~110 MB, no Node.js needed).
ARG TAILWIND_VERSION=latest
RUN set -eux; \
    curl -fsSL -o /tmp/tailwindcss \
        "https://github.com/tailwindlabs/tailwindcss/releases/${TAILWIND_VERSION}/download/tailwindcss-linux-x64"; \
    install -m 0755 /tmp/tailwindcss /usr/local/bin/tailwindcss; \
    /usr/local/bin/tailwindcss --help >/dev/null

WORKDIR /src

# Copy project files first so `dotnet restore` is cacheable.
COPY ["src/AlMahmoud.Web/AlMahmoud.Web.csproj",          "src/AlMahmoud.Web/"]
COPY ["src/AlMahmoud.Data/AlMahmoud.Data.csproj",        "src/AlMahmoud.Data/"]
COPY ["AlMahmoud.slnx",                                  "."]

RUN dotnet restore "src/AlMahmoud.Web/AlMahmoud.Web.csproj"

# Bring in the rest of the source.
COPY . .

# Compile Tailwind v4 BEFORE the dotnet publish, so wwwroot/app.css is present
# in the published output. Mirrors the local MSBuild `BuildTailwind` target.
RUN tailwindcss \
        -i src/AlMahmoud.Web/Styles/app.tailwind.css \
        -o src/AlMahmoud.Web/wwwroot/app.css \
        --minify

RUN dotnet publish "src/AlMahmoud.Web/AlMahmoud.Web.csproj" \
        -c $BUILD_CONFIGURATION \
        -o /app/publish \
        --no-restore \
        /p:UseAppHost=false \
        /p:TailwindBuild=false

# ---------- final image ----------
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .

# Listen on the same port exposed above.
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_NOLOGO=true

ENTRYPOINT ["dotnet", "AlMahmoud.Web.dll"]
