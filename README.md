# System Resource Monitor (.NET 6 Cross-Platform Daemon)

A lightweight, cross-platform background worker (daemon) built in C# and .NET 6. It continuously monitors system hardware telemetry (CPU, Private RAM, and Disk Usage) and broadcasts this data to dynamically loaded plugins without modifying the core application logic.

## Overview, Design Decisions, and Challenges

At its core, this application acts as a highly resilient background worker that continuously monitors vital system health metrics without bogging down the host machine. By adopting Clean Architecture and the Strategy Pattern, the core rules of the application are completely isolated from the messy, platform-specific details of Windows, Linux, or macOS APIs. This design choice means developers can easily plug in new features or support new operating systems without altering or breaking the core application.

The most significant architectural challenge was designing a modular "plugin" system that wouldn't crash the main application if an external integration failed. Historically, loading external code dynamically could cause "DLL Hell"—where conflicting library versions bring down the whole system. We solved this by leveraging .NET's modern `AssemblyLoadContext` feature, which places every plugin into its own secure memory "sandbox". For example, if the REST API plugin drops its network connection or relies on a different version of a library, the error is safely caught and contained within its sandbox. This allows the main application to continue running and logging to the local file without interruption. Furthermore, we utilized a single pooled `HttpClient` for the REST API plugin to manage network connections efficiently and prevent TCP port exhaustion under heavy polling loads.

## Prerequisites

* .NET 6.0 SDK or later installed on the host machine.
* Access to a terminal or command prompt.
* (For Windows telemetry) Standard User permissions for RAM/Disk, or Administrative privileges to fully access Windows `PerformanceCounter` for CPU tracking.

## Solution Structure

* `SystemMonitor.Core`: The domain models and plugin contracts (Zero external dependencies).
* `SystemMonitor.Infrastructure`: OS-specific telemetry extraction strategies.
* `SystemMonitor.ConsoleApp`: The `IHostedService` entry point handling the polling loop and Dependency Injection (DI).
* `SystemMonitor.Plugins.*`: Isolated integration libraries loaded dynamically at runtime.
* `SystemMonitor.Tests`: Unit tests utilizing xUnit and Moq.

## How to Build and Run

**1. Build the Core Application**
Navigate to the root directory containing the `.sln` file and build the host application in Release mode:bash
dotnet build SystemMonitor.ConsoleApp -c Release


**2. Publish the Plugins**
The architecture is designed to look for compiled plugins dynamically in a `Plugins` folder next to the host executable. Publish the included sample plugins directly into that target directory:

```bash
dotnet publish SystemMonitor.Plugins.RestApi -c Release -o ./SystemMonitor.ConsoleApp/bin/Release/net6.0/Plugins

dotnet publish SystemMonitor.Plugins.FileLogger -c Release -o ./SystemMonitor.ConsoleApp/bin/Release/net6.0/Plugins

```

**3. Configure the Environment**
Open `SystemMonitor.ConsoleApp/bin/Release/net6.0/appsettings.json` and ensure your desired target API endpoint and logging intervals are set:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.Hosting.Lifetime": "Information"
    }
  },
  "Monitoring": {
    "IntervalSeconds": 5
  },
  "Plugins": {
    "RestApi": {
      "EndpointUrl": "[https://api.example.com/v1/telemetry](https://api.example.com/v1/telemetry)"
    },
    "FileLogger": {
      "FilePath": "metrics_output.log"
    }
  }
}

```

**4. Execute the Daemon**
Navigate to the project folder and start the console application. Use `Ctrl+C` to gracefully cancel the background service.

```bash
dotnet run --project {Complete path to the ConsoleApp.csproj}
In my case : 
dotnet run --project C:\Users\USER\SystemMonitor\SystemMonitor.ConsoleApp\SystemMonitor.ConsoleApp.csproj

```

## Running the Test Suite

This project uses `xUnit` and `Moq` for isolated unit testing, verifying the core orchestrator without relying on physical hardware APIs. To execute the test suite, run:

```bash
cd SystemMonitor.Tests
dotnet test

```

```

```