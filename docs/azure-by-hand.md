# Deploy to Azure by hand

You build everything yourself, one command at a time:
- no `infra/setup.sh`
- no Bicep
- no GitHub Actions

The end result is the same app those files would make.

Want one command instead? Fill in `infra/settings.sh` (copy it from `infra/settings.example.sh`) and run `./infra/setup.sh`. See `.claude/rules/app/publish-azure.md`.

## What you build

```
Your Mac ──docker push──▶ ghcr.io            (warehouse for images)
                              │ pull
                              ▼
Azure  rg-profesi-jemaat                     (resource group = one box for everything)
        └─ profesi-jemaat-env                (environment = the apartment building)
             └─ profesi-jemaat               (container app = one apartment, runs your image)
                              │ SQL over TLS
                              ▼
Neon Postgres, AWS Singapore                 (the data lives here, outside Azure)
```

What happens when the container starts ([Program.cs](../src/ProfesiJemaat.Api/Program.cs)):
1. It reads `ConnectionStrings:Default`. If it's missing, the app stops at once.
2. It runs the EF Core migrations on Neon. This creates or updates the tables.
3. It creates the admin from `Admin:Email` and `Admin:Password`, but only if there is no admin yet.
4. It serves the API on `/api/...` and the React app on every other path.

**Use one terminal tab for all steps.**
- The steps keep values in shell variables, such as `$IMAGE` and `$DB_CONN`.
- If you close the tab, the variables are gone. Run step 0 again, and step 1's `read` lines.

---

## Step 0: names

```bash
cd ~/Documents/keprofesian
RG=rg-profesi-jemaat
LOCATION=southeastasia
ENV_NAME=profesi-jemaat-env
APP=profesi-jemaat
GH_USER=your-github-username
IMAGE=ghcr.io/$GH_USER/profesi-jemaat:v1
```

- `GH_USER` must be lowercase. Image names can't have capitals.
- `southeastasia` is Singapore, close to the members.

## Step 1: Neon database

1. Go to neon.tech and create a project:
   - Region: **AWS Asia Pacific (Singapore)**.
   - Postgres **17**, the same version as the local `docker compose` database.
2. Click **Connect**:
   - Choose **.NET**.
   - Turn **Connection pooling off**. One small container needs only a few connections.
   - Keep `SSL Mode=Require` in the string.
3. Put the secrets into variables without saving them in your shell history:

```bash
echo -n "Neon connection string: "; read -rs DB_CONN; echo
echo -n "Admin email: "; read -r ADMIN_EMAIL
echo -n "Admin password: "; read -rs ADMIN_PASSWORD; echo
```

- **Bad:** `DB_CONN="Host=...;Password=abc123"`. The password is saved in `~/.zsh_history` forever.
- **Better:** `read -rs`. You paste it, nothing shows on screen, and nothing goes into the history.

## Step 2: build the image for Azure's CPU

- **Bad:** `docker build -t $IMAGE .`
  - Your Mac is `arm64` (Apple silicon), so this builds an arm64 image.
  - Azure Container Apps runs only `linux/amd64`.
  - The container would crash at start with `exec format error`.
- **Better:**

```bash
docker buildx build --platform linux/amd64 -t $IMAGE --load .
```

- `npm` and `dotnet` run on your Mac's own CPU (`--platform=$BUILDPLATFORM` in the Dockerfile). They only *produce* amd64 output (`-a $TARGETARCH`).
- Why: running them as amd64 needs emulation (QEMU). .NET crashes under QEMU with errors like `AccessViolationException` during `dotnet restore`.

What the [Dockerfile](../Dockerfile) does, in 3 stages:
1. `node:24-alpine` runs `npm run build` on your Mac's CPU. The React app goes to `src/ProfesiJemaat.Api/wwwroot`.
2. `dotnet/sdk:10.0` runs on your Mac's CPU too. It runs `dotnet publish -a amd64` on the API, with that `wwwroot` inside it.
3. `dotnet/aspnet:10.0` is a small, amd64, runtime-only image. It only gets the published files (no commands run in it), and it listens on **port 8080**.

Check:

```bash
docker image inspect $IMAGE --format '{{.Os}}/{{.Architecture}}'
```

You want to see `linux/amd64`.

## Step 3: run the image on your Mac, against Neon

Why do this:
- If it fails here, the problem is the image or Neon, not Azure.
- It's much easier to debug on your own machine.

Run a native (arm64) build of the same Dockerfile, not `$IMAGE`:
- `$IMAGE` is amd64. On your Mac it would run .NET under emulation (QEMU), and crash.
- Same Dockerfile and same code. Only the CPU type differs. Azure runs `$IMAGE` on real amd64 machines.

```bash
docker build -t profesi-jemaat:local .
docker run --rm -it -p 8080:8080 \
  -e ConnectionStrings__Default="$DB_CONN" \
  -e Admin__Email="$ADMIN_EMAIL" \
  -e Admin__Password="$ADMIN_PASSWORD" \
  profesi-jemaat:local
```

- `ConnectionStrings__Default` with `__` becomes the config key `ConnectionStrings:Default`. ASP.NET Core does this for every environment variable.
- **Use your real admin email and password here.**
  - The admin is created only once.
  - If you test with `test@test.com`, that admin stays in Neon, and Azure's settings later won't change it.

In another terminal tab:

```bash
curl http://localhost:8080/api/health
```

- You want `ok`.
- Open http://localhost:8080. You should see the React app.
- In Neon's **Tables** page you should now see `__EFMigrationsHistory`, `AdminUsers`, `MasterMembers`, `Profiles`, `ProfileLinks`, `MasterListImports` and `DataProtectionKeys`.

Press Ctrl+C in the first tab to stop it.

## Step 4: push the image to GitHub Container Registry (ghcr.io)

You need two GitHub tokens, both **classic**, because ghcr.io doesn't accept fine-grained tokens. Make them at GitHub > Settings > Developer settings > Personal access tokens > Tokens (classic).

| Token | Scope | Used by | Why separate |
|---|---|---|---|
| `PUSH_TOKEN` | `write:packages` | your Mac, to push | Can change images, so it stays on your Mac |
| `PULL_TOKEN` | `read:packages` | Azure, to pull | If it leaks, nobody can push a bad image with it |

```bash
echo -n "Push token: "; read -rs PUSH_TOKEN; echo
echo "$PUSH_TOKEN" | docker login ghcr.io -u $GH_USER --password-stdin
docker push $IMAGE
echo -n "Pull token: "; read -rs PULL_TOKEN; echo
```

- **Bad:** `docker login -p $PUSH_TOKEN`. The token shows up in `ps` and in your history.
- **Better:** `--password-stdin`.
- The package is **private**. You can see it at `https://github.com/<you>?tab=packages`.
- A private image is fine, because Azure gets `PULL_TOKEN` in step 8.

## Step 5: Azure CLI and login

```bash
brew install azure-cli
az login
az account show --query "{name:name, id:id, user:user.name}" -o table
```

- Check that this is your **personal** subscription, not a work one.
- If it isn't: `az account set --subscription <id>`.

```bash
az extension add --name containerapp --upgrade
az provider register --namespace Microsoft.App --wait
```

- The `containerapp` extension adds the `az containerapp ...` commands.
- `provider register` turns on the Container Apps service in your subscription. A new subscription has it off.

## Step 6: resource group

```bash
az group create --name $RG --location $LOCATION
```

- A resource group is a box. Everything in the next steps goes in it.
- Deleting the box deletes everything inside it (step 11).
- In the Portal: **Resource groups > rg-profesi-jemaat**.

## Step 7: Container Apps environment

```bash
az containerapp env create \
  --name $ENV_NAME \
  --resource-group $RG \
  --location $LOCATION \
  --logs-destination none
```

- The environment is the apartment building. It holds the shared network and the shared HTTPS front door. Apps are the apartments.
- **Bad:** leaving out `--logs-destination`.
  - The default makes a Log Analytics workspace.
  - That costs money per GB of logs.
- **Better:** `none`. You read logs live instead (step 9).
- This takes a few minutes.

## Step 8: the container app

```bash
az containerapp create \
  --name $APP \
  --resource-group $RG \
  --environment $ENV_NAME \
  --image $IMAGE \
  --registry-server ghcr.io \
  --registry-username $GH_USER \
  --registry-password "$PULL_TOKEN" \
  --target-port 8080 \
  --ingress external \
  --cpu 0.25 --memory 0.5Gi \
  --min-replicas 0 --max-replicas 1 \
  --secrets "db-connection=$DB_CONN" "admin-password=$ADMIN_PASSWORD" \
  --env-vars ConnectionStrings__Default=secretref:db-connection \
             Admin__Email="$ADMIN_EMAIL" \
             Admin__Password=secretref:admin-password \
  --query properties.configuration.ingress.fqdn -o tsv
```

It prints the app's address, something like `profesi-jemaat.<random>.southeastasia.azurecontainerapps.io`.

What each part does:

| Flag | What it does | Why this value |
|---|---|---|
| `--registry-*` | How Azure logs in to ghcr.io to pull the private image | Read-only token |
| `--target-port 8080` | Where Azure sends traffic inside the container | The Dockerfile sets `ASPNETCORE_URLS=http://+:8080`. With port 80, traffic goes to a port nobody listens on. |
| `--ingress external` | Gives the app a public HTTPS address | Azure handles the HTTPS certificate. The app gets plain HTTP plus an `X-Forwarded-Proto: https` header. `UseForwardedHeaders` in `Program.cs` reads that header, so the login cookie is marked `Secure`. |
| `--cpu 0.25 --memory 0.5Gi` | The smallest size | Stays inside the free monthly grant |
| `--min-replicas 0` | Scale to zero: no container runs when nobody visits | Free when idle. Like a motion-sensor light. The cost is a few seconds' wait on the first visit. |
| `--max-replicas 1` | Never more than one container | Only one container runs the migrations at start |
| `--secrets` + `secretref:` | Secret values, used by name | See below |

Secrets vs plain env vars:
- **Bad:** `--env-vars Admin__Password="$ADMIN_PASSWORD"`.
  - The password is shown in plain text in the Portal.
  - Anyone with read access to the app can see it.
  - It's like a note stuck on the fridge.
- **Better:** store it as a secret, and point to it with `secretref:admin-password`.
  - The Portal hides the value.
  - It's like a locked drawer, and the env var only says which drawer.
- `Admin__Email` isn't secret, so it stays a plain value.

## Step 9: check it

```bash
URL=https://$(az containerapp show -n $APP -g $RG --query properties.configuration.ingress.fqdn -o tsv)
curl -i $URL/api/health
```

- The first call can take 10–20 seconds. The container starts and Neon wakes up (cold start). The next calls are fast.
- Open `$URL/admin`, log in, and upload the master list xlsx.

Logs (visit the URL first, because with 0 replicas there is nothing to stream):

```bash
az containerapp logs show -n $APP -g $RG --follow --tail 50
az containerapp logs show -n $APP -g $RG --type system --tail 50
```

- `console` (the default) shows the app's own output.
- `system` shows what Azure did: pulling the image, starting and stopping containers.
- In the Portal: the app > **Revisions and replicas**, and **Log stream**.

When something is wrong:

| You see | Cause | Fix |
|---|---|---|
| `exec format error` in the system logs | arm64 image | Step 2 with `--platform linux/amd64` |
| `unauthorized` or `manifest unknown` in the system logs | Wrong token, wrong user or a typo in the image name | Check `PULL_TOKEN` has `read:packages`, and check `$IMAGE` |
| Console log says `Missing connection string` | The env var is missing or misspelled | Check `ConnectionStrings__Default` (two underscores) |
| Npgsql error about SSL or password | Wrong Neon string | Copy it again, with `SSL Mode=Require` |
| Login works but you're logged out after a restart | The login keys weren't saved in Postgres | Check the `DataProtectionKeys` table exists in Neon |

## Step 10: ship a new version

```bash
IMAGE=ghcr.io/$GH_USER/profesi-jemaat:v2
docker buildx build --platform linux/amd64 -t $IMAGE --load .
docker push $IMAGE
az containerapp update -n $APP -g $RG --image $IMAGE
```

- Each change to the image, env vars or scale settings makes a new **revision**, a numbered snapshot of the container setup.
- The app is in single-revision mode: the new revision gets all traffic, and the old one stops.
- **Bad:** pushing to `:v1` again, or always using `:latest`.
  - The image name doesn't change, so Azure sees no change and makes no new revision.
  - You also can't tell which code is running.
- **Better:** a new tag every time. The automated version uses the git commit SHA.
- `az containerapp revision list -n $APP -g $RG -o table` shows the history.

## Step 11: costs and cleanup

- **Budget alert:** Portal > **Cost Management > Budgets > Add**. Set €1 with an email alert. Alerts can lag by up to a day.
- **Remove everything** when you're done learning:
  ```bash
  az group delete --name $RG
  ```
  - This deletes the box and everything in it. You can't undo it.
  - Neon and the ghcr.io package aren't in Azure. Delete them in their own dashboards.

---

## How this maps to the automated files

The files in `infra/` and `.github/` do the same steps, written down once so they can be repeated.

| By hand | Automated |
|---|---|
| Step 2: `docker buildx build --platform linux/amd64` | [deploy.yml:53](../.github/workflows/deploy.yml#L53) (`platforms: linux/amd64`) |
| Step 4: `docker login` with your own token | [deploy.yml:48](../.github/workflows/deploy.yml#L48), using GitHub's built-in `GITHUB_TOKEN`, with no token for you to manage |
| Step 6: `az group create` | [deploy-bicep.sh:40](../infra/deploy-bicep.sh#L40) |
| Step 7: `az containerapp env create --logs-destination none` | [main.bicep:40](../infra/main.bicep#L40), which has no logs settings |
| Step 8: `--target-port 8080 --ingress external` | [main.bicep:61](../infra/main.bicep#L61) |
| Step 8: `--cpu 0.25 --memory 0.5Gi` | [main.bicep:81](../infra/main.bicep#L81) |
| Step 8: `--secrets` and `secretref:` | [main.bicep:23](../infra/main.bicep#L23) and [main.bicep:85](../infra/main.bicep#L85) |
| Step 8: `--min-replicas 0 --max-replicas 1` | [main.bicep:119](../infra/main.bicep#L119) |
| Step 8: `--registry-*` | [main.bicep:68](../infra/main.bicep#L68) |
| Not done by hand: health probes on `/api/health` | [main.bicep:99](../infra/main.bicep#L99). By hand, Azure only checks that port 8080 accepts a connection. |
| Step 10: `az containerapp update --image` | [deploy.yml:64](../.github/workflows/deploy.yml#L64) |
| You run `az login` as yourself | [setup-gactions-login.sh:38](../infra/setup-gactions-login.sh#L38): GitHub proves who it is to Azure (OIDC), so no password is stored anywhere |

- You can run `setup.sh` on top of the by-hand setup if both use the same names (`APP_NAME`, `RESOURCE_GROUP`).
- The Bicep then takes over the app's settings, such as secrets, size and probes.
