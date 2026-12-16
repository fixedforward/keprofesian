#!/usr/bin/env bash
#
# Builds the app image for linux/amd64 on this Mac and pushes it to ghcr.io.
# Needs GHCR_USERNAME and GHCR_PUSH_TOKEN (write:packages) in infra/settings.sh.
#
# Prints only the image name on stdout, so you can pass it on:
#   ./infra/deploy-bicep.sh "$(./infra/build-image.sh)"

set -euo pipefail
source "$(dirname "${BASH_SOURCE[0]}")/lib/common.sh"

load_settings
ask_if_empty GHCR_USERNAME "GHCR username"
ask_if_empty GHCR_PUSH_TOKEN "GHCR push token (write:packages)" secret

command -v docker >/dev/null || fail "Docker is needed to build the image."

# Image names must be lowercase. The date-time tag is new on every run,
# so Azure always sees a change and you can tell which build runs.
GHCR_OWNER="$(echo "$GHCR_USERNAME" | tr '[:upper:]' '[:lower:]')"
IMAGE="ghcr.io/${GHCR_OWNER}/${APP_NAME}:$(date +%Y%m%d-%H%M%S)"
echo "Building and pushing $IMAGE (linux/amd64)." >&2

# --password-stdin keeps the token out of the process list and the shell history.
echo "$GHCR_PUSH_TOKEN" | docker login ghcr.io --username "$GHCR_USERNAME" --password-stdin >&2

# Azure Container Apps only runs linux/amd64. A plain build on an Apple silicon Mac makes arm64.
docker buildx build --platform linux/amd64 --tag "$IMAGE" --push "$REPO_ROOT" >&2

echo "$IMAGE"
