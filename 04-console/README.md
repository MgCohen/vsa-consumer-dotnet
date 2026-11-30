# 04-console

An Umpire VSA console app: 1 feature module and 1 plugin module, with no views. The console host runs one `IncrementRequest`, the handler writes each value, and the app stops with exit code 0. It uses the default VSA architecture, and a finding of the architecture check stops the build.

## Flow of one run

```mermaid
flowchart LR
    C[Command line] --> H[ConsoleHost]
    H -->|IBus| I[IncrementHandler]
    I -->|derives from| J[JournaledHandler]
    I --> S[CountStore]
    I --> W[CountWriter]
```

## Differences from a web app

| Item | Web app (01-minimal) | Console app (04-console) |
|---|---|---|
| SDK | `Microsoft.NET.Sdk.Web` | `Microsoft.NET.Sdk`, `OutputType` `Exe` |
| Packages | `Umpire.Web`, `Umpire.Engine` | `Umpire.Vsa`, `Umpire.Console`, `Umpire.Engine` |
| Host in `Program.cs` | `new WebHost(args)` | `new ConsoleHost(args)` |
| Views | `Views/`, Blazor pages | None |
| Presenter | `CounterPresenter` drives the request | None |
| Output | The page shows the value | `CountWriter` writes each value |

The console host runs one request, and then the app stops. Each option `--Name value` gives a parameter of the request record. An error gives exit code 1.

The VSA rules do not let `Program.cs` or `App/Host/` use a presenter, a request or a message result (`UMP020101`). So the app has no presenter. The handler writes the output through `CountWriter` in `Infrastructure/`. A handler cannot use the request of another slice. So `IncrementRequest` has the parameter `Times`, and one request does all the steps.

The console host has no log provider. So `JournaledHandler` writes its log lines to a null logger, and the console does not show them.

## Files

| File | Part | Shows |
|---|---|---|
| `Terminal.csproj` | Root project | Console SDK and the 3 packages |
| `.umpireconfig` | Umpire settings | `umpire.check.mode = "Error"` |
| `App/Program.cs` | Entry | The console host runs the app |
| `App/TerminalApp.cs` | App class | `App<VsaKernel>` selects the VSA pack |
| `App/Features/Counter/CounterModule.cs` | Module class | Registers `CountStore` and `CountWriter` |
| `App/Features/Counter/Infrastructure/CountStore.cs` | Infrastructure | The value in memory |
| `App/Features/Counter/Infrastructure/CountWriter.cs` | Infrastructure | Writes one value to the console |
| `App/Features/Counter/Slices/Increment/` | Slice | Request, response, handler |
| `App/Plugins/Journal/JournalPlugin.cs` | Plugin class | The plugin module |
| `App/Plugins/Journal/Handlers/Requests/JournaledHandler.cs` | Plugin handler base | Writes a log line for each request |

`Directory.Build.props`, `nuget.config` and `.gitignore` come from `umpire new app` with no change.

## Build and run

1. Set the token: `export GITHUB_TOKEN=$(gh auth token)`.
2. Build: `dotnet build Terminal.slnx`. The engine line is `umpire-engine: 0 errors, 0 warnings`.
3. Run: `dotnet run --project Terminal.csproj`. The app writes `Count: 1` to `Count: 3`.
4. Run with a count: `dotnet run --project Terminal.csproj -- --times 5`.

```text
$ dotnet run --project Terminal.csproj
Count: 1
Count: 2
Count: 3
```
