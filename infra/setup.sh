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
# It runs these steps, which you can also run on their own:
#   build-image.sh          build and push the image (only with GHCR_PUSH_TOKEN)
#   deploy-bicep.sh         resource group, main.bicep, secrets
#   setup-gactions-login.sh OIDC login for GitHub Actions (only with GITHUB_REPO)
#
# Safe to run again: it keeps the image that runs now (unless you build a new one)
# and reuses the GitHub login it made before.

set -euo pipefail
source "$(dirname "${BASH_SOURCE[0]}")/lib/common.sh"

load_settings

# Ask everything up front, so the run doesn't stop for a question after a long build.
ask_if_empty DB_CONNECTION_STRING "Neon connection string (.NET format, with SSL Mode=Require)" secret
ask_if_empty ADMIN_EMAIL "Admin email"
ask_if_empty ADMIN_PASSWORD "Admin password" secret

# Building the image here also needs a way for Azure to pull it back,
# because a newly pushed ghcr.io package is private.
if [[ -n "$GHCR_PUSH_TOKEN" ]]; then
  ask_if_empty GHCR_USERNAME "GHCR username"
  ask_if_empty GHCR_PULL_TOKEN "GHCR pull token (read:packages)" secret
fi

use_azure_subscription

IMAGE=""
if [[ -n "$GHCR_PUSH_TOKEN" ]]; then
  IMAGE="$("$INFRA_DIR/build-image.sh")"
fi

"$INFRA_DIR/deploy-bicep.sh" ${IMAGE:+"$IMAGE"}

if [[ -n "$GITHUB_REPO" ]]; then
  "$INFRA_DIR/setup-gactions-login.sh"
fi
