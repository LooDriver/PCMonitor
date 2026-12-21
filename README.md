# PC Monitor

### Live system monitoring in a web dashboard

PC Monitor is a personal project for monitoring computer hardware from a browser. The app collects system metrics through platform-specific providers and streams updates to the dashboard with SignalR.

**[English](README.en.md) | [Русский](README.ru.md)**

## Features

- **CPU monitoring** — current processor load.
- **Memory monitoring** — available and total RAM, with usage percentage.
- **Storage overview** — capacity, used space, and free space for volumes or mounted file systems.
- **GPU monitoring on Windows** — GPU load, temperature, and video memory when available from the hardware and monitoring library.
- **Live dashboard** — metrics are refreshed automatically through SignalR without reloading the page.
- **Platform-specific collection** — separate provider implementations for Windows and Linux.

## Project status

The project is an actively developed prototype. The solution builds and its 27 current unit tests pass. The dashboard has been checked on Windows and on Ubuntu 26.04.1 under WSL2.

Linux CPU, memory, and storage metrics are available. Linux GPU metrics are not implemented yet. In WSL2, mounted Windows volumes can report capacity while their device name appears as `Unknown`. Linux publishing also needs a configuration cleanup because the API and web projects contain `appsettings` files with colliding publish paths.

## Run locally

### Requirements

- .NET 10 SDK
- Windows or Linux (Linux has been checked under WSL2)

### Start the web app

From the repository root, run:

```bash
dotnet run --project PCMonitor.Core/PCMonitor.Core.csproj
```

Open the address printed in the terminal. The included launch profiles use `http://localhost:5155` and `https://localhost:7042`.

The app selects its metrics providers based on the operating system where it runs. On Linux, CPU ticks and memory information are read from `/proc`; file system statistics are read with `statvfs`.

## Build and tests

```bash
dotnet build PCMonitor.slnx
dotnet test PCMonitor.slnx
```

The test project uses xUnit and Moq and currently covers CPU, memory, and storage providers.

## Solution structure

| Project | Responsibility |
| --- | --- |
| `PCMonitor.Api` | Metric models, provider interfaces, and Windows/Linux data providers |
| `PCMonitor.Core` | ASP.NET Core dashboard, SignalR hub, and background metrics worker |
| `PCMonitor.Tests` | Unit tests for metric providers |

## Technology

- C# and ASP.NET Core on .NET 10
- SignalR for live updates
- TypeScript and JavaScript for the browser dashboard
- LibreHardwareMonitor for Windows hardware metrics
- xUnit and Moq for tests

## Documentation

- [Read this README in English](README.en.md)
- [Читать README на русском](README.ru.md)
