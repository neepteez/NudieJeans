# Bygger både React-frontenden och .NET-API:et till en enda container.
# API:et serverar den byggda frontenden från samma adress, så det blir en enda driftsättning.

# 1) Bygg frontenden
FROM node:22 AS frontend
WORKDIR /frontend
COPY frontend/package*.json ./
RUN npm install --no-audit --no-fund
COPY frontend/ ./
RUN npm run build

# 2) Bygg och publicera API:et (global.json kopieras inte med, så SDK-versionen i bilden används)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/ ./src/
RUN dotnet publish src/Reparationstavlan.Api/Reparationstavlan.Api.csproj -c Release -o /app/publish
COPY --from=frontend /frontend/dist /app/publish/wwwroot

# 3) Slutlig bild (bara det som behövs för att köra)
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish ./

# Databasen läggs i /tmp (SQLite med påhittad testdata som skapas vid start).
# OBS: den nollställs vid varje omstart eller ny version, vilket räcker för den här demon.
ENV ConnectionStrings__Default="Data Source=/tmp/reparationstavlan.db" \
    ASPNETCORE_FORWARDEDHEADERS_ENABLED=true

# Hosten (t.ex. Render) anger porten i miljövariabeln PORT. Hemligheten Jwt__Key sätts på hosten, aldrig här.
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-8080} exec dotnet Reparationstavlan.Api.dll"]
