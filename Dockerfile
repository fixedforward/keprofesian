FROM node:24-alpine AS web
WORKDIR /src/web
COPY web/package.json web/package-lock.json ./
RUN npm ci
COPY web/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Directory.Build.props ./
COPY src/ProfesiJemaat.Api/ProfesiJemaat.Api.csproj src/ProfesiJemaat.Api/
COPY src/ProfesiJemaat.Core/ProfesiJemaat.Core.csproj src/ProfesiJemaat.Core/
RUN dotnet restore src/ProfesiJemaat.Api/ProfesiJemaat.Api.csproj
COPY src/ src/
COPY --from=web /src/src/ProfesiJemaat.Api/wwwroot src/ProfesiJemaat.Api/wwwroot
RUN dotnet publish src/ProfesiJemaat.Api/ProfesiJemaat.Api.csproj -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app ./
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "ProfesiJemaat.Api.dll"]
