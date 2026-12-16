# Publish to Azure (free)

One Docker container on Azure Container Apps (Consumption, scale to zero), data in Neon Postgres. A push to `main` runs the tests, builds the image, pushes it to `ghcr.io` and updates the app. See `.github/workflows/deploy.yml`.

1. **Neon**: create a free project in AWS Singapore (`ap-southeast-1`). In the dashboard open **Connect**, choose the **.NET** connection string, and keep `SSL Mode=Require` in it.
2. **Settings**: copy `infra/settings.example.sh` to `infra/settings.sh` and fill it in. Git ignores `settings.sh`. A secret left empty is asked for when the script runs.
   - `RESEND_API_KEY` and `RESEND_FROM` are required: without them the app does not start, because members log in with an emailed code.
3. **Azure**: install the Azure CLI, run `az login`, then `./infra/setup.sh`.
   - It shows the subscription and asks before it changes anything.
   - With `GHCR_PUSH_TOKEN` set, it builds the image for `linux/amd64` on this Mac and pushes it to `ghcr.io`, so the real app runs at once. Azure pulls it with `GHCR_PULL_TOKEN` (`read:packages`).
   - It creates the resource group and deploys `infra/main.bicep`.
   - With `GITHUB_REPO` set, it sets up a GitHub login without stored passwords (OIDC, Contributor on that resource group only).
   - It is safe to run again: without a push token it keeps the image that runs now, and it reuses the GitHub login it made before.
   - `setup.sh` only runs three step scripts, which you can also run on their own. All of them read `infra/settings.sh`.
     - `./infra/build-image.sh`: builds and pushes the image, and prints its name.
     - `./infra/deploy-bicep.sh [image]`: deploys `main.bicep`. Without an image it keeps the one that runs now, e.g. after you change a secret in `settings.sh`.
     - `./infra/setup-gactions-login.sh`: the GitHub Actions OIDC login.
     - Example, a new build from this Mac: `./infra/deploy-bicep.sh "$(./infra/build-image.sh)"`.
4. **GitHub** (only for deploys from GitHub Actions): set the secrets (`AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`) and variables (`AZURE_RESOURCE_GROUP`, `AZURE_CONTAINERAPP_NAME`) that the script prints, then push to `main`.
5. **Placeholder image**: on a first run without a push token, the app runs Microsoft's `aspnetapp` sample (it also listens on port 8080) until the first real deploy. While it runs, the Bicep skips the `/api/health` probes, because the sample has no such route. For a deploy from GitHub Actions without a pull token, make the `ghcr.io` package public (GitHub profile > Packages > the package > Package settings).
6. **Budget alert**: in Azure Cost Management, create a budget of 1 euro with an email alert.

Free-tier notes:

- Min replicas is 0, so the first visit after some idle time waits a few seconds while the container starts.
- Neon suspends the database when idle, so that first request can be slower too. The app retries short connection drops.
- The container has no Log Analytics workspace, to avoid surprise costs. Use `az containerapp logs show` to read logs.
