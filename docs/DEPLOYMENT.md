# Azure deployment and CI/CD

Flow: push to GitHub -> build and test -> Docker image -> push to GitHub Container Registry (ghcr.io) -> approval -> deploy to Azure App Service.

## 1. GitHub
1. Run `setup.ps1` once so that `Data/Migrations` exists.
2. Create a repository and push. The `build-test` and `docker` jobs run now. `deploy` is skipped until step 4.
3. After the first push to `main`, open the package under your GitHub profile > Packages and make it **public** (the image holds no secrets), or add registry credentials to the Web App.

## 2. Azure resources (portal.azure.com)
Use Azure for Students if you are eligible.
1. **Azure SQL Database**: create a server and a database `GadgetGharDb` (choose the free offer if it is shown). Under Networking enable "Allow Azure services" and add your own IP.
2. **Web App**: Publish = Container, OS = Linux, plan B1. Use any public image for now.
3. Web App > Environment variables:

| Name | Value |
|---|---|
| `ConnectionStrings__DefaultConnection` | ADO.NET connection string of the Azure SQL database |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | `true` |
| `WEBSITES_PORT` | `8080` |
| `WEBSITES_ENABLE_APP_SERVICE_STORAGE` | `true` |
| `Storage__UploadPath` | `/home/uploads` |
| `DataProtection__KeysPath` | `/home/keys` |
| `Seed__AdminEmail` | your admin email |
| `Seed__AdminPassword` | a strong password |

4. Web App > Configuration: turn on "SCM Basic Auth Publishing", then download the publish profile.

## 3. Database migration (controlled process)
1. Open the workflow run in GitHub > Artifacts > `migration-script` and read `migrate.sql`.
2. For an existing database, note the restore point (Azure SQL keeps automatic backups) or export a copy.
3. Azure portal > database > Query editor > run `migrate.sql`.
4. Only then approve the deployment.

## 4. Connect GitHub to Azure
In the repository Settings:
- Environments > New environment `production` > Required reviewers > add yourself.
- Secrets and variables > Actions > Secret `AZURE_WEBAPP_PUBLISH_PROFILE` = content of the publish profile.
- Variables > `AZURE_WEBAPP_NAME` = the Web App name.

Push to `main` again, apply the migration (step 3) before the first approval, then approve. The workflow finishes by calling `/health`.

Environment approval is available for public repositories on GitHub Free; private repositories need a paid plan or GitHub Education.

## Troubleshooting
- Web App > Log stream shows startup errors.
- "Cannot open server": check the SQL firewall and the connection string.
- Image pull failed: the ghcr.io package is still private.
