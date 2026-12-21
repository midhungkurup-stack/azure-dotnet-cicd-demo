# Azure Zero-Cost .NET 11 API CI/CD Pipeline

An end-to-end, zero-cost CI/CD deployment demo for a **.NET 11 Minimal API** hosted on **Linux Azure App Service (Free F1 Tier)** using **Azure CLI** and **GitHub Actions**.

This project demonstrates automated infrastructure provisioning, continuous deployment, real-time monitoring, and safe rollback procedures executed entirely from the command line.

---

## Architecture & Tech Stack

- **Application:** .NET 11 Minimal API (`/`, `/health`)
- **Cloud Provider:** Microsoft Azure (`Central India`)
- **Hosting:** Azure App Service (Linux, Free `F1` tier)
- **Monitoring:** Azure Monitor (Built-in Platform Metrics) & Application Insights
- **CI/CD:** GitHub Actions (automated build & deploy on push to `main`)
- **Automation / IaC:** Azure CLI (`az`)

```text
Developer Push (main)
        │
        ▼
  GitHub Actions  ──►  Build & Publish (.NET 11)  ──►  Azure App Service (Linux F1)
                                                               │
                                                               ▼
                                                    Azure Monitor / Metrics


```

---

## Step-by-Step CLI Implementation

### 1. Local Setup & Verification
```bash
dotnet run
# Verified locally at http://localhost:5053
```

### 2. Provision Azure Infrastructure (Azure CLI)
```bash
az login

az group create --name rg-dotnet-cicd-demo --location centralindia

az appservice plan create --name plan-dotnet-free --resource-group rg-dotnet-cicd-demo --sku F1 --is-linux

az webapp create --name zerocost-dotnet-api-midhun --resource-group rg-dotnet-cicd-demo --plan plan-dotnet-free --runtime "DOTNETCORE:11.0"

az monitor app-insights component create --app zerocost-dotnet-api-midhun-insights --location centralindia --resource-group rg-dotnet-cicd-demo
```

### 3. CI/CD Deployment & Verification (v2 Rollout)
```bash
git diff
git add .
git commit -m "Update API message to v2"
git push origin main
```

### 4. Safe Rollback Procedure
```bash
git revert HEAD --no-edit
git push origin main
```

---

## Verification & Screenshots

### 1. Local API Output
![Local API Output](screenshots/01-local-api-output.jpg)

### 2. Initial Live Deployment (v1)
![Live API v1](screenshots/02-live-api-v1.jpg)

### 3. Automated CI/CD Update (v2 Verified)
![Live API v2 Verified](screenshots/03-live-api-v2-verified.jpg)

### 4. Application Insights Monitoring
![Application Insights Overview](screenshots/04-application-insights-overview.png)
