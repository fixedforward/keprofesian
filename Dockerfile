# The build stages run on the build machine's own CPU ($BUILDPLATFORM) and only produce output for the
# target. .NET crashes under QEMU emulation, e.g. in an amd64 build on an Apple silicon Mac.
FROM --platform=$BUILDPLATFORM public.ecr.aws/docker/library/node:24-alpine AS web
WORKDIR /src/web
COPY web/package.json web/package-lock.json ./
RUN npm ci
COPY web/ ./
ARG VITE_DEV_LOGIN=false
RUN npm run build

FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG TARGETARCH
WORKDIR /src
COPY Directory.Build.props ./
COPY src/ProfesiJemaat.Api/ProfesiJemaat.Api.csproj src/ProfesiJemaat.Api/
COPY src/ProfesiJemaat.Common/ProfesiJemaat.Common.csproj src/ProfesiJemaat.Common/
COPY src/ProfesiJemaat.Core/ProfesiJemaat.Core.csproj src/ProfesiJemaat.Core/
COPY src/ProfesiJemaat.Services/ProfesiJemaat.Services.csproj src/ProfesiJemaat.Services/
RUN dotnet restore src/ProfesiJemaat.Api/ProfesiJemaat.Api.csproj -a $TARGETARCH
COPY src/ src/
COPY --from=web /src/src/ProfesiJemaat.Api/wwwroot src/ProfesiJemaat.Api/wwwroot
RUN dotnet publish src/ProfesiJemaat.Api/ProfesiJemaat.Api.csproj -a $TARGETARCH -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app ./
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "ProfesiJemaat.Api.dll"]
