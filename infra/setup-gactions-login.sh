#!/usr/bin/env bash
#
# Lets GitHub Actions deploy to the resource group without a stored password.
# GitHub proves who it is to Azure with OIDC, and gets Contributor on this resource group only.
# Each step checks first, so a re-run reuses what exists instead of making a copy.
#
# Run it once. It writes down in Entra ID which GitHub repo and branch to trust.
# The tokens below are new on every deploy and last only minutes.
#
# Token flow on every push to main (.github/workflows/deploy.yml):
#   1. The job asks GitHub's OIDC server (token.actions.githubusercontent.com) for an ID token.
#      It may, because of "permissions: id-token: write".
#   2. GitHub returns a signed JWT with, among others:
#        iss = https://token.actions.githubusercontent.com
#        sub = repo:<owner>@<owner id>/<repo>@<repo id>:ref:refs/heads/main
#        aud = api://AzureADTokenExchange
#   3. azure/login sends that JWT, with AZURE_CLIENT_ID and AZURE_TENANT_ID, to Entra ID.
#   4. Entra ID checks GitHub's signature, then compares iss, sub and aud with the federated
#      credential made below. One different character in sub and the login fails.
#   5. Entra ID returns a short-lived Azure access token for the app registration made below.
#   6. The job uses it to tell the container app which new image to run.
#      Azure then pulls that image from ghcr.io itself, with the registry-password secret.
#
# Needs GITHUB_REPO (owner/name) in infra/settings.sh. Run it after deploy-bicep.sh made the resource group.

set -euo pipefail
source "$(dirname "${BASH_SOURCE[0]}")/lib/common.sh"

load_settings
ask_if_empty GITHUB_REPO "GitHub repo (owner/name)"
use_azure_subscription

echo "Setting up GitHub login (OIDC) for $GITHUB_REPO."
APP_DISPLAY_NAME="github-${APP_NAME}-deploy"
SCOPE="/subscriptions/${SUBSCRIPTION_ID}/resourceGroups/${RESOURCE_GROUP}"

# The app registration: GitHub's identity in your Azure directory.
CLIENT_ID="$(az ad app list --display-name "$APP_DISPLAY_NAME" --query "[0].appId" -o tsv)"
if [[ -z "$CLIENT_ID" ]]; then
  CLIENT_ID="$(az ad app create --display-name "$APP_DISPLAY_NAME" --query appId -o tsv)"
fi

# The service principal: the part of that identity that can get roles.
PRINCIPAL_ID="$(az ad sp show --id "$CLIENT_ID" --query id -o tsv 2>/dev/null || true)"
if [[ -z "$PRINCIPAL_ID" ]]; then
  PRINCIPAL_ID="$(az ad sp create --id "$CLIENT_ID" --query id -o tsv)"
fi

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

# Trust GitHub's login tokens, but only for pushes to main of this repo.
if [[ -z "$(az ad app federated-credential list --id "$CLIENT_ID" --query "[?name=='github-main'].name" -o tsv)" ]]; then
  az ad app federated-credential create \
    --id "$CLIENT_ID" \
    --parameters "{\"name\":\"github-main\",\"issuer\":\"https://token.actions.githubusercontent.com\",\"subject\":\"repo:${GITHUB_REPO}:ref:refs/heads/main\",\"audiences\":[\"api://AzureADTokenExchange\"]}" \
    --output none
fi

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
