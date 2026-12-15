#!/usr/bin/env bash
#
# Deploys Profesi Jemaat to Azure Container Apps, with its data in Neon Postgres.
#
# How to use:
#   1. Copy infra/settings.example.sh to infra/settings.sh.
#   2. Fill in infra/settings.sh (git ignores it, so your secrets stay out of the repo).
#   3. Run az login.
#   4. Run ./infra/setup.sh.
#
# Safe to run again: it keeps the image that runs now (unless you build a new one)
# and reuses the GitHub login it made before.

# Stop on the first error (-e), on unset variables (-u) and on a failure inside a pipe (pipefail).
set -euo pipefail


# ---------------------------------------------------------------------------
# 1. Paths and helpers.
# ---------------------------------------------------------------------------

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"
SETTINGS_FILE="$SCRIPT_DIR/settings.sh"

# Prints a message to stderr and stops the script.
fail() {
  echo "$1" >&2
  exit 1
}

# Asks for a value only when the settings file left it empty.
# Usage: ask_if_empty VARIABLE_NAME "Question" [secret].
# With "secret", what you type isn't shown on screen.
ask_if_empty() {
  local name="$1" prompt="$2" mode="${3:-}" value=""

  # ${!name} reads the variable whose name is in $name, e.g. $ADMIN_PASSWORD.
  if [[ -n "${!name:-}" ]]; then
    return
  fi

  if [[ "$mode" == "secret" ]]; then
    read -r -s -p "$prompt: " value
    echo
  else
    read -r -p "$prompt: " value
  fi
  [[ -n "$value" ]] || fail "$name is required."

  # Sets the variable named in $name. Works on the macOS default bash 3.2.
  printf -v "$name" '%s' "$value"
}


# ---------------------------------------------------------------------------
# 2. Load settings from infra/settings.sh.
# ---------------------------------------------------------------------------

[[ -f "$SETTINGS_FILE" ]] || fail "Missing infra/settings.sh. Copy infra/settings.example.sh to infra/settings.sh and fill it in."
source "$SETTINGS_FILE"

# Defaults for values that are missing or empty in the settings file.
LOCATION="${LOCATION:-southeastasia}"
APP_NAME="${APP_NAME:-profesi-jemaat}"
RESOURCE_GROUP="${RESOURCE_GROUP:-rg-${APP_NAME}}"
GHCR_USERNAME="${GHCR_USERNAME:-}"
GHCR_PUSH_TOKEN="${GHCR_PUSH_TOKEN:-}"
GHCR_PULL_TOKEN="${GHCR_PULL_TOKEN:-}"
GITHUB_REPO="${GITHUB_REPO:-}"


# ---------------------------------------------------------------------------
# 3. Ask for required values that are still empty.
# ---------------------------------------------------------------------------

ask_if_empty DB_CONNECTION_STRING "Neon connection string (.NET format, with SSL Mode=Require)" secret
ask_if_empty ADMIN_EMAIL "Admin email"
ask_if_empty ADMIN_PASSWORD "Admin password" secret

# Building the image here also needs a way for Azure to pull it back,
# because a newly pushed ghcr.io package is private.
if [[ -n "$GHCR_PUSH_TOKEN" ]]; then
  ask_if_empty GHCR_USERNAME "GHCR username"
  ask_if_empty GHCR_PULL_TOKEN "GHCR pull token (read:packages)" secret
fi
if [[ -n "$GHCR_PULL_TOKEN" && -z "$GHCR_USERNAME" ]]; then
  fail "Set GHCR_USERNAME in infra/settings.sh to go with GHCR_PULL_TOKEN."
fi


# ---------------------------------------------------------------------------
# 4. Pick the Azure subscription and confirm it.
#    This guards against deploying into a work subscription by mistake.
# ---------------------------------------------------------------------------

command -v az >/dev/null || fail "Install the Azure CLI first: brew install azure-cli"
az account show --output none 2>/dev/null || fail "Log in to Azure first: az login"

if [[ -n "${SUBSCRIPTION_ID:-}" ]]; then
  az account set --subscription "$SUBSCRIPTION_ID"
fi
SUBSCRIPTION_ID="$(az account show --query id -o tsv)"
SUBSCRIPTION_NAME="$(az account show --query name -o tsv)"
TENANT_ID="$(az account show --query tenantId -o tsv)"

echo "Subscription: $SUBSCRIPTION_NAME ($SUBSCRIPTION_ID)"
echo "Directory (tenant): $TENANT_ID"
read -r -p "Deploy to this subscription? [y/N] " CONFIRM
[[ "$CONFIRM" == "y" || "$CONFIRM" == "Y" ]] || fail "Stopped. Set SUBSCRIPTION_ID in infra/settings.sh to pick another subscription."


# ---------------------------------------------------------------------------
# 5. Choose the image: build a new one, or keep the one that runs now.
# ---------------------------------------------------------------------------

IMAGE=""
if [[ -n "$GHCR_PUSH_TOKEN" ]]; then
  command -v docker >/dev/null || fail "Docker is needed to build the image."

  # Image names must be lowercase. The date-time tag is new on every run,
  # so Azure always sees a change and you can tell which build runs.
  GHCR_OWNER="$(echo "$GHCR_USERNAME" | tr '[:upper:]' '[:lower:]')"
  IMAGE="ghcr.io/${GHCR_OWNER}/${APP_NAME}:$(date +%Y%m%d-%H%M%S)"
  echo "Building and pushing $IMAGE (linux/amd64)."

  # --password-stdin keeps the token out of the process list and the shell history.
  echo "$GHCR_PUSH_TOKEN" | docker login ghcr.io --username "$GHCR_USERNAME" --password-stdin

  # Azure Container Apps only runs linux/amd64. A plain build on an Apple silicon Mac makes arm64.
  docker buildx build --platform linux/amd64 --tag "$IMAGE" --push "$REPO_ROOT"
else
  # No new build: reuse the image the app runs now, so a re-run doesn't reset it to the placeholder.
  # On a first run the app doesn't exist yet, so this stays empty and the Bicep uses its placeholder.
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


# ---------------------------------------------------------------------------
# 6. Create the resource group and deploy infra/main.bicep.
#    The Bicep makes the Container Apps environment and the app,
#    with the secrets, env vars, size, scaling and health probes.
# ---------------------------------------------------------------------------

echo "Creating resource group $RESOURCE_GROUP in $LOCATION."
az group create --name "$RESOURCE_GROUP" --location "$LOCATION" --output none

echo "Deploying infra/main.bicep."
# ${IMAGE:+"image=$IMAGE"} adds the image parameter only when IMAGE isn't empty.
FQDN="$(az deployment group create \
  --resource-group "$RESOURCE_GROUP" \
  --template-file "$SCRIPT_DIR/main.bicep" \
  --parameters \
    location="$LOCATION" \
    appName="$APP_NAME" \
    dbConnectionString="$DB_CONNECTION_STRING" \
    adminEmail="$ADMIN_EMAIL" \
    adminPassword="$ADMIN_PASSWORD" \
    registryUsername="$REGISTRY_USERNAME" \
    registryPassword="$GHCR_PULL_TOKEN" \
    ${IMAGE:+"image=$IMAGE"} \
  --query properties.outputs.fqdn.value -o tsv)"


# ---------------------------------------------------------------------------
# 7. GitHub Actions login (only when GITHUB_REPO is set).
#    GitHub proves who it is to Azure with OIDC, so no password is stored in GitHub.
#    Each step checks first, so a re-run reuses what exists instead of making a copy.
# ---------------------------------------------------------------------------

CLIENT_ID=""
if [[ -n "$GITHUB_REPO" ]]; then
  echo "Setting up GitHub login (OIDC) for $GITHUB_REPO."
  APP_DISPLAY_NAME="github-${APP_NAME}-deploy"
  SCOPE="/subscriptions/${SUBSCRIPTION_ID}/resourceGroups/${RESOURCE_GROUP}"

  # 7a. The app registration: GitHub's identity in your Azure directory.
  CLIENT_ID="$(az ad app list --display-name "$APP_DISPLAY_NAME" --query "[0].appId" -o tsv)"
  if [[ -z "$CLIENT_ID" ]]; then
    CLIENT_ID="$(az ad app create --display-name "$APP_DISPLAY_NAME" --query appId -o tsv)"
  fi

  # 7b. The service principal: the part of that identity that can get roles.
  PRINCIPAL_ID="$(az ad sp show --id "$CLIENT_ID" --query id -o tsv 2>/dev/null || true)"
  if [[ -z "$PRINCIPAL_ID" ]]; then
    PRINCIPAL_ID="$(az ad sp create --id "$CLIENT_ID" --query id -o tsv)"
  fi

  # 7c. Contributor on this resource group only.
  # The object ID and principal type skip a directory lookup that can fail
  # for a few seconds after a new service principal is made.
  if [[ -z "$(az role assignment list --assignee "$PRINCIPAL_ID" --role Contributor --scope "$SCOPE" --query "[0].id" -o tsv)" ]]; then
    az role assignment create \
      --assignee-object-id "$PRINCIPAL_ID" \
      --assignee-principal-type ServicePrincipal \
      --role Contributor \
      --scope "$SCOPE" \
      --output none
  fi

  # 7d. Trust GitHub's login tokens, but only for pushes to main of this repo.
  if [[ -z "$(az ad app federated-credential list --id "$CLIENT_ID" --query "[?name=='github-main'].name" -o tsv)" ]]; then
    az ad app federated-credential create \
      --id "$CLIENT_ID" \
      --parameters "{\"name\":\"github-main\",\"issuer\":\"https://token.actions.githubusercontent.com\",\"subject\":\"repo:${GITHUB_REPO}:ref:refs/heads/main\",\"audiences\":[\"api://AzureADTokenExchange\"]}" \
      --output none
  fi
fi


# ---------------------------------------------------------------------------
# 8. Summary.
# ---------------------------------------------------------------------------

echo
echo "App URL: https://${FQDN}"
if [[ -z "$IMAGE" ]]; then
  echo "The app runs Microsoft's placeholder image. Set GHCR_PUSH_TOKEN in infra/settings.sh and run this script again, or push to main with GitHub Actions set up."
fi

if [[ -n "$GITHUB_REPO" ]]; then
  cat <<SUMMARY

In GitHub (Settings > Secrets and variables > Actions) set:

Secrets:
  AZURE_CLIENT_ID       = ${CLIENT_ID}
  AZURE_TENANT_ID       = ${TENANT_ID}
  AZURE_SUBSCRIPTION_ID = ${SUBSCRIPTION_ID}

Variables:
  AZURE_RESOURCE_GROUP     = ${RESOURCE_GROUP}
  AZURE_CONTAINERAPP_NAME  = ${APP_NAME}
SUMMARY
fi
