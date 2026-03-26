# SRE Agent Sample Web App

ASP.NET Core web application designed for Azure SRE Agent monitoring and troubleshooting.

## Features

- **Health Check Endpoints**: `/health`, `/health/ready`, `/health/live`
- **Application Insights**: Integrated telemetry for request tracing, dependency tracking, and exception logging
- **Info API**: `/api/info` — Returns app metadata (version, runtime, hostname)
- **Stress Test**: `/api/stress/{seconds}` — Simulates CPU load for scaling tests (max 30s)
- **Razor Pages UI**: Simple web frontend

## Deployment

### Deploy to Azure App Service

```bash
# Build and publish
dotnet publish -c Release -o ./publish

# ZIP deploy
cd publish && zip -r ../app.zip . && cd ..
az webapp deploy -g <resource-group> -n <webapp-name> --src-path app.zip --type zip
```

### App Service Configuration

| Setting | Value |
|---------|-------|
| Runtime | .NET 8 |
| Health Check Path | `/health` |
| HTTPS Only | `true` |
| Min TLS Version | `1.2` |

### Required App Settings

| Setting | Purpose |
|---------|---------|
| `APPLICATIONINSIGHTS_CONNECTION_STRING` | Application Insights telemetry |

## SRE Agent Integration

This app is monitored by Azure SRE Agent with the `appservice-*` skills:

| Skill | What it checks |
|-------|----------------|
| `appservice-health-monitoring` | `/health` endpoint, HTTP errors, response times |
| `appservice-diagnostics-logging` | App Insights queries, console logs, exceptions |
| `appservice-scaling-performance` | CPU/memory metrics, auto-scale rules |
| `appservice-deployment-management` | Deployment status, slot management |
| `appservice-security-configuration` | TLS, auth, IP restrictions |

## Endpoints

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/` | GET | Home page |
| `/health` | GET | Full health check (JSON) |
| `/health/ready` | GET | Readiness probe |
| `/health/live` | GET | Liveness probe |
| `/api/info` | GET | Application metadata |
| `/api/stress/{seconds}` | GET | CPU stress test (max 30s) |

## License

MIT
