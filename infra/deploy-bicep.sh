#!/usr/bin/env bash
#
# Creates the resource group and deploys infra/main.bicep: the Container Apps environment and the app,
# with the secrets, env vars, size, scaling and health probes.
#
# Usage: ./infra/deploy-bicep.sh [image]
#   With an image, the app runs that image.
#   Without one, it keeps the image that runs now, so you can change a secret without a new build.
#   On a first run without an image, the Bicep uses its placeholder.

set -euo pipefail
source "$(dirname "${BASH_SOURCE[0]}")/lib/common.sh"

load_settings
ask_if_empty DB_CONNECTION_STRING "Neon connection string (.NET format, with SSL Mode=Require)" secret
ask_if_empty ADMIN_EMAIL "Admin email"
ask_if_empty ADMIN_PASSWORD "Admin password" secret
ask_if_empty RESEND_API_KEY "Resend API key (re_...)" secret
ask_if_empty RESEND_FROM "Sender of the code emails, e.g. Profesi Jemaat <noreply@example.com>"
if [[ -n "$GHCR_PULL_TOKEN" && -z "$GHCR_USERNAME" ]]; then
  fail "Set GHCR_USERNAME in infra/settings.sh to go with GHCR_PULL_TOKEN."
fi

use_azure_subscription

IMAGE="${1:-}"
if [[ -z "$IMAGE" ]]; then
  IMAGE="$(az resource show \
    --resource-group "$RESOURCE_GROUP" \
    --resource-type Microsoft.App/containerApps \
    --name "$APP_NAME" \
    --query "properties.template.containers[0].image" -o tsv 2>/dev/null || true)"
fi

# Azure gets registry credentials only when there is a pull token. Without one, the package must be public.
REGISTRY_USERNAME=""
if [[ -n "$GHCR_PULL_TOKEN" ]]; then
  REGISTRY_USERNAME="$GHCR_USERNAME"
fi

echo "Creating resource group $RESOURCE_GROUP in $LOCATION."
az group create --name "$RESOURCE_GROUP" --location "$LOCATION" --output none

echo "Deploying infra/main.bicep."
# ${IMAGE:+"image=$IMAGE"} adds the image parameter only when IMAGE isn't empty.
FQDN="$(az deployment group create \
  --resource-group "$RESOURCE_GROUP" \
  --template-file "$INFRA_DIR/main.bicep" \
  --parameters \
    location="$LOCATION" \
    appName="$APP_NAME" \
    dbConnectionString="$DB_CONNECTION_STRING" \
    adminEmail="$ADMIN_EMAIL" \
    adminPassword="$ADMIN_PASSWORD" \
    resendApiKey="$RESEND_API_KEY" \
    resendFrom="$RESEND_FROM" \
    registryUsername="$REGISTRY_USERNAME" \
    registryPassword="$GHCR_PULL_TOKEN" \
    ${IMAGE:+"image=$IMAGE"} \
  --query properties.outputs.fqdn.value -o tsv)"

echo
echo "App URL: https://${FQDN}"
if [[ -z "$IMAGE" ]]; then
  echo "The app runs Microsoft's placeholder image. Run ./infra/build-image.sh and pass its image to this script, or push to main with GitHub Actions set up."
fi
