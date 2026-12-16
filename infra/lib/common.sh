# Helpers shared by the scripts in infra/. Source this file, don't run it.
#
# setup.sh loads the settings and confirms the subscription once, then exports them,
# so the step scripts it runs don't load settings.sh again or ask twice.

INFRA_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
REPO_ROOT="$(cd "$INFRA_DIR/.." && pwd)"
SETTINGS_FILE="$INFRA_DIR/settings.sh"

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
    echo >&2
  else
    read -r -p "$prompt: " value
  fi
  [[ -n "$value" ]] || fail "$name is required."

  # Sets the variable named in $name. Works on the macOS default bash 3.2.
  printf -v "$name" '%s' "$value"
  export "$name"
}

# Loads infra/settings.sh and fills in defaults. Skipped when a parent script already did it,
# so a value typed at a prompt isn't wiped by the empty value in settings.sh.
load_settings() {
  if [[ -n "${SETTINGS_LOADED:-}" ]]; then
    return
  fi

  [[ -f "$SETTINGS_FILE" ]] || fail "Missing infra/settings.sh. Copy infra/settings.example.sh to infra/settings.sh and fill it in."
  # shellcheck source=/dev/null
  source "$SETTINGS_FILE"

  LOCATION="${LOCATION:-southeastasia}"
  APP_NAME="${APP_NAME:-profesi-jemaat}"
  RESOURCE_GROUP="${RESOURCE_GROUP:-rg-${APP_NAME}}"
  SUBSCRIPTION_ID="${SUBSCRIPTION_ID:-}"
  DB_CONNECTION_STRING="${DB_CONNECTION_STRING:-}"
  ADMIN_EMAIL="${ADMIN_EMAIL:-}"
  ADMIN_PASSWORD="${ADMIN_PASSWORD:-}"
  RESEND_API_KEY="${RESEND_API_KEY:-}"
  RESEND_FROM="${RESEND_FROM:-}"
  GHCR_USERNAME="${GHCR_USERNAME:-}"
  GHCR_PUSH_TOKEN="${GHCR_PUSH_TOKEN:-}"
  GHCR_PULL_TOKEN="${GHCR_PULL_TOKEN:-}"
  GITHUB_REPO="${GITHUB_REPO:-}"

  export LOCATION APP_NAME RESOURCE_GROUP SUBSCRIPTION_ID \
    DB_CONNECTION_STRING ADMIN_EMAIL ADMIN_PASSWORD RESEND_API_KEY RESEND_FROM \
    GHCR_USERNAME GHCR_PUSH_TOKEN GHCR_PULL_TOKEN GITHUB_REPO
  export SETTINGS_LOADED=1
}

# Picks the Azure subscription and asks you to confirm it.
# This guards against deploying into a work subscription by mistake.
use_azure_subscription() {
  if [[ -n "${SUBSCRIPTION_CONFIRMED:-}" ]]; then
    return
  fi

  command -v az >/dev/null || fail "Install the Azure CLI first: brew install azure-cli"
  az account show --output none 2>/dev/null || fail "Log in to Azure first: az login"

  if [[ -n "$SUBSCRIPTION_ID" ]]; then
    az account set --subscription "$SUBSCRIPTION_ID"
  fi
  SUBSCRIPTION_ID="$(az account show --query id -o tsv)"
  SUBSCRIPTION_NAME="$(az account show --query name -o tsv)"
  TENANT_ID="$(az account show --query tenantId -o tsv)"

  echo "Subscription: $SUBSCRIPTION_NAME ($SUBSCRIPTION_ID)" >&2
  echo "Directory (tenant): $TENANT_ID" >&2
  local confirm=""
  read -r -p "Deploy to this subscription? [y/N] " confirm
  [[ "$confirm" == "y" || "$confirm" == "Y" ]] || fail "Stopped. Set SUBSCRIPTION_ID in infra/settings.sh to pick another subscription."

  export SUBSCRIPTION_ID SUBSCRIPTION_NAME TENANT_ID
  export SUBSCRIPTION_CONFIRMED=1
}
