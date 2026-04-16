# SETUP.MD

## Prerequisites

- .NET 10 SDK

### Supported platforms

- [x] Linux
- [x] Windows
- [x] macOS

## Environment Variables

None required. This project has no external dependencies.

## Setup

```bash [linux/mac]
dotnet restore HealthScoreApi.slnx
```

```powershell [windows]
dotnet restore HealthScoreApi.slnx
```

## Build

```bash [linux/mac]
dotnet build HealthScoreApi.slnx --configuration Release
```

```powershell [windows]
dotnet build HealthScoreApi.slnx --configuration Release
```

## Test

```bash [linux/mac]
dotnet test HealthScoreApi.slnx --configuration Release --no-build
```

```powershell [windows]
dotnet test HealthScoreApi.slnx --configuration Release --no-build
```

## Rebuild + Test

```bash [linux/mac]
dotnet build HealthScoreApi.slnx --configuration Release
dotnet test HealthScoreApi.slnx --configuration Release --no-build
```

```powershell [windows]
dotnet build HealthScoreApi.slnx --configuration Release
dotnet test HealthScoreApi.slnx --configuration Release --no-build
```
