# 01-minimal

The smallest Umpire VSA web app: 1 feature module, 1 plugin module and 1 view. It uses the default VSA architecture. It has no test project. Each build runs the architecture check, and a finding stops the build.

## Flow of one click

```mermaid
flowchart LR
    V[CounterPage] --> P[CounterPresenter]
    P -->|IBus| H[IncrementHandler]
    H -->|derives from| J[JournaledHandler]
    H --> S[CountStore]
```

## Files

| File | Part | Shows |
|---|---|---|
| `Minimal.csproj` | Root project | Packages `Umpire.Web` and `Umpire.Engine` |
| `.umpireconfig` | Umpire settings | `umpire.check.mode = "Error"` |
| `App/Program.cs` | Entry | The web host runs the app |
| `App/MinimalApp.cs` | App class | `App<VsaKernel>` selects the VSA pack |
| `App/Features/Counter/CounterModule.cs` | Module class | Registers `CountStore` |
| `App/Features/Counter/Infrastructure/CountStore.cs` | Infrastructure | The value in memory |
| `App/Features/Counter/Slices/Increment/` | Slice | Request, response, handler |
| `App/Features/Counter/Presenters/CounterPresenter.cs` | Presenter | Sends the request, keeps the value |
| `App/Plugins/Journal/JournalPlugin.cs` | Plugin class | The plugin module |
| `App/Plugins/Journal/Handlers/Requests/JournaledHandler.cs` | Plugin handler base | Writes a log line for each request |
| `Views/Pages/CounterPage.razor` | View | Shows the value and the button |

The other files (`Views/App.razor`, `Views/Routes.razor`, `Views/_Imports.razor`, `Directory.Build.props`, `nuget.config`, `.gitignore`, `Properties/launchSettings.json`) come from `umpire new app` with no change.

## Build and run

1. Set the token: `export GITHUB_TOKEN=$(gh auth token)`.
2. Build: `dotnet build Minimal.slnx`. The last engine line is `umpire-engine: 0 errors, 0 warnings`.
3. Run: `dotnet run`.
4. Open http://localhost:5080 and click **Add 1**. The log shows `Journal: IncrementRequest gave IncrementResponse { Value = 1 }`.

## See a rule error

Add a use that the VSA rules forbid, for example a use of `CountStore` in `CounterPresenter`. Then build. The engine gives `UMP020101`, and the build fails.
