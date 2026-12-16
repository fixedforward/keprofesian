# Copy this file to infra/settings.sh and fill it in. Git ignores settings.sh, so your secrets stay out of the repo.
# A secret you leave empty is asked for when a script in infra/ runs.

# Azure. Leave SUBSCRIPTION_ID empty to use the one `az login` picked.
SUBSCRIPTION_ID=""
LOCATION="southeastasia"
APP_NAME="profesi-jemaat"
RESOURCE_GROUP="rg-profesi-jemaat"

# Neon: the .NET connection string, with SSL Mode=Require.
DB_CONNECTION_STRING=""

# Login for the /admin page. Used only when the app starts and no admin exists yet.
ADMIN_EMAIL=""
ADMIN_PASSWORD=""

# Resend: the API key (re_...) the app uses to send email.
RESEND_API_KEY=""
# The sender of the login code emails, on a domain you verified in Resend,
# e.g. "Profesi Jemaat <noreply@example.com>".
RESEND_FROM=""

# ghcr.io, with your GitHub username and classic tokens.
# Push token (write:packages): set it to build and push the image from this Mac.
# Empty: Azure runs a placeholder image until GitHub Actions deploys.
# Pull token (read:packages): Azure uses it to pull the private image.
GHCR_USERNAME=""
GHCR_PUSH_TOKEN=""
GHCR_PULL_TOKEN=""

# owner/name of the GitHub repo that deploys with GitHub Actions. Empty: skip the GitHub login setup.
GITHUB_REPO=""
