# PC Monitor

[English](#english) | [Русский](#russian)

<a id="english"></a>

PC Monitor is a personal project for viewing live system metrics in a web dashboard. It uses ASP.NET Core and SignalR to send hardware data from platform-specific providers to the browser.

> The project is under active development. Windows metrics have been verified on a Windows machine, and Linux metrics have been viewed in Ubuntu 26.04.1 running under WSL2. Linux GPU metrics are not implemented yet.

## Features

- Live CPU and memory usage, refreshed approximately once per second.
- GPU load, temperature, and video memory metrics on Windows when supported hardware data is available.
- Storage capacity and usage for mounted volumes or file systems.
- Platform-specific providers for Windows and Linux.
- SignalR updates without refreshing the page.
- Unit tests for CPU, memory, and storage providers.

## Requirements

- .NET 10 SDK
- Windows or Linux (Linux support is currently verified in WSL2)

## Run locally

From the repository root:

```bash
dotnet run --project PCMonitor.Core/PCMonitor.Core.csproj
```

The launch profiles configure the app at `http://localhost:5155` and `https://localhost:7042`. Open the URL printed by `dotnet run`.

The application selects its metrics providers based on the operating system where it runs. On Linux, CPU and memory metrics are read from `/proc`, and file system statistics use `statvfs`.

## Build and test

```bash
dotnet build PCMonitor.slnx
dotnet test PCMonitor.slnx
```

## Current limitations

- Linux GPU metrics currently report as unavailable.
- In WSL2, mounted Windows volumes can show an `Unknown` device name even when their capacity metrics are available.
- Linux publishing currently needs a configuration cleanup: the API and web projects contain `appsettings.json` files with the same publish path.
- Hardware metric availability depends on the operating system, permissions, and installed hardware.

## Project structure

| Project | Purpose |
| --- | --- |
| `PCMonitor.Api` | Metric DTOs, provider interfaces, and Windows/Linux providers |
| `PCMonitor.Core` | ASP.NET Core web app, dashboard, SignalR hub, and background metric worker |
| `PCMonitor.Tests` | Unit tests for metric providers |

## Technology

- C# and ASP.NET Core (.NET 10)
- SignalR
- TypeScript and JavaScript
- xUnit and Moq

<a id="russian"></a>

## PC Monitor (русский)

PC Monitor — личный проект для просмотра системных показателей в веб-интерфейсе. Приложение использует ASP.NET Core и SignalR, чтобы передавать данные от платформенных провайдеров оборудования в браузер.

> Проект находится в разработке. Метрики Windows проверены на компьютере с Windows, а Linux-интерфейс проверен в Ubuntu 26.04.1 под WSL2. Сбор метрик GPU в Linux пока не реализован.

### Возможности

- Текущая загрузка процессора и использование памяти с обновлением примерно раз в секунду.
- Загрузка и температура GPU, а также использование видеопамяти в Windows, если оборудование предоставляет эти данные.
- Объём и занятое место на накопителях и смонтированных файловых системах.
- Отдельные провайдеры метрик для Windows и Linux.
- Обновление интерфейса через SignalR без перезагрузки страницы.
- Модульные тесты провайдеров процессора, памяти и накопителей.

### Требования

- .NET 10 SDK
- Windows или Linux (Linux проверен в WSL2)

### Локальный запуск

Из корневой папки репозитория выполните:

```bash
dotnet run --project PCMonitor.Core/PCMonitor.Core.csproj
```

Профили запуска настраивают адреса `http://localhost:5155` и `https://localhost:7042`. Откройте адрес, который напечатает `dotnet run`.

Приложение выбирает провайдеры в зависимости от операционной системы, на которой запущено. В Linux данные CPU и памяти читаются из `/proc`, а статистика файловых систем — через `statvfs`.

### Сборка и тесты

```bash
dotnet build PCMonitor.slnx
dotnet test PCMonitor.slnx
```

### Текущие ограничения

- В Linux метрики GPU пока возвращаются как недоступные.
- В WSL2 для примонтированных Windows-разделов может отображаться имя устройства `Unknown`, хотя сведения о свободном и занятом месте доступны.
- Для публикации Linux-сборки нужно устранить конфликт конфигураций: в API и веб-проекте есть файлы `appsettings.json` с одинаковым путём в публикации.
- Доступность метрик зависит от ОС, прав и установленного оборудования.

### Структура решения

| Проект | Назначение |
| --- | --- |
| `PCMonitor.Api` | DTO метрик, интерфейсы провайдеров и реализации для Windows/Linux |
| `PCMonitor.Core` | Веб-приложение ASP.NET Core, панель мониторинга, SignalR hub и фоновый сбор метрик |
| `PCMonitor.Tests` | Модульные тесты провайдеров метрик |

### Технологии

- C# и ASP.NET Core (.NET 10)
- SignalR
- TypeScript и JavaScript
- xUnit и Moq
