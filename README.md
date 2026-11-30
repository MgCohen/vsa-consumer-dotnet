# vsa-consumer-dotnet

A .NET app that uses the published Umpire packages from [vsa-template](https://github.com/MgCohen/vsa-template), with the VSA pack. It has one feature module (`Counter`) and one plugin module (`Journal`). CI restores, builds, checks and tests the app with the packages from GitHub Packages, so it is also the release check of Umpire for .NET.

## What the app shows

```mermaid
flowchart LR
    V[CounterPanel view] --> P[CounterPresenter]
    P -->|IBus| J[Journal pipeline]
    H[HTTP POST] --> J
    J --> IH[IncrementHandler]
    IH -->|CounterIncremented| P
    J -->|WriteJournal| L[JournalLog]
```

| Part | File | Shows |
|---|---|---|
| App class | `App/ConsumerApp.cs` | The kernel of the pack |
| Entry | `App/Program.cs` | The web host |
| Module class | `App/Features/Counter/CounterModule.cs` | Settings, services, repository |
| Plugin class | `App/Plugins/Journal/JournalPlugin.cs` | Settings, a custom pipeline |
| Validator | `Slices/Increment/IncrementValidator.cs` | A check before the handler |
| Command | `Slices/Reset/` | A message for other modules |
| Presenter | `Presenters/CounterPresenter.cs` | Requests down, events up |
| Tests | `Tests/` | Unit, composition and architecture tests |

## Start a project

1. Set the token for GitHub Packages:
   ```bash
   export GITHUB_TOKEN=$(gh auth token)
   ```
2. Make the app. The folder must have a `nuget.config` with the Umpire feed, for example the one of this repo:
   ```bash
   dotnet tool exec Umpire.Cli@0.2.0-preview.25 -y -- new app Consumer
   ```
3. Add the code:
   ```bash
   cd Consumer
   dotnet tool exec Umpire.Cli@0.2.0-preview.25 -y -- add module Counter
   dotnet tool exec Umpire.Cli@0.2.0-preview.25 -y -- add request Increment -m Counter
   dotnet tool exec Umpire.Cli@0.2.0-preview.25 -y -- add request GetCount -m Counter
   dotnet tool exec Umpire.Cli@0.2.0-preview.25 -y -- add command Reset -m Counter
   dotnet tool exec Umpire.Cli@0.2.0-preview.25 -y -- add plugin Journal
   ```
4. Run the tests and the app:
   ```bash
   dotnet test --solution Consumer.slnx
   dotnet run --project Consumer.csproj
   ```

The tool writes only new files. The code in the slices, the module classes and `Tests/` is custom code on top of them.

## Use Umpire as a dependency

The app gets Umpire from NuGet packages only. It has no copy of the framework source, and no Umpire SDK.

| File | Umpire item |
|---|---|
| `dotnet-tools.json` | `umpire.cli` version |
| `Consumer.csproj` | `Microsoft.NET.Sdk.Web`, `Umpire.Web`, `Umpire.Engine` |
| `Tests/App.Tests.csproj` | `Umpire.Testing` |
| `Directory.Build.props` | All build output in `artifacts~/` |
| `.umpireconfig` | Rule values and module settings |
| `nuget.config` | The GitHub Packages feed, token from `GITHUB_TOKEN` |

`Consumer.csproj` is the one root project. It compiles each file in `App/` and `Views/`. A module, a slice or a plugin module needs no project.

GitHub Packages needs a token, also for public packages:

| Where | Token |
|---|---|
| GitHub Actions | `GITHUB_TOKEN` of the workflow |
| Dev machine | `gh auth token`, after `gh auth refresh -s read:packages` |

## Composition root

The app class names the kernel of the pack, and the entry gives the host:

```csharp
public class ConsumerApp : App<VsaKernel>;

return await AppBuilder<ConsumerApp>.WithHost(new WebHost(args)).Run();
```

The `Composer` configures the parts in this order:

```mermaid
flowchart TD
    A[AppTypes finds modules] --> B[VSA kernel install]
    B --> C[Plugin classes: Journal]
    C --> D[Module classes: Counter]
    D --> E[Host step: WebHost]
```

### A module class

A module class inherits `Module` or `Module<TSettings>`. The `Composer` reads its settings, calls `Validate`, then calls `Configure`.

```csharp
public sealed class CounterModule : Module<CounterSettings> {
    protected override void Configure(IServiceCollection services, CounterSettings settings) {
        services.AddSingleton(new TallyStore(Tally.Create(TallyId.Main, settings.Max)));
        services.AddScoped<IRepository<Tally, TallyId>, TallyRepository>();
    }

    protected override IEnumerable<string> Validate(CounterSettings settings) {
        if (settings.Max is < 1 or > CounterSettings.Limit) {
            yield return $"Max must be 1 to {CounterSettings.Limit}.";
        }
    }
}
```

The module class registers only what the kernel cannot find. The kernel finds the handlers, the validators and the presenters by their base types.

### A plugin class

A plugin module is in `App/Plugins/<Name>/`, and its class inherits `Plugin` or `Plugin<TSettings>`. The `Composer` configures the plugin classes before the module classes.

```csharp
services.AddPipeline(new PipelineBuilder(typeof(Journaled<>))
    .HandlersOf(typeof(RequestHandler<,>))
    .SingleHandler()
    .EndsRun()
    .CallsRequestHandlers()
    .AfterStep<WriteJournal>());
```

A request that derives from `Journaled<TResponse>` goes through this pipeline. Other requests use the default request pipeline. `WriteJournal` derives from the untyped `AfterStep`, because the pipeline type is an open generic type.

### Settings

`.umpireconfig` gives the settings of each module class, in a table with the module name:

```toml
[Counter]
Max = 5

[Journal]
MaxLines = 50
```

If a value is not valid, the start stops with `The settings of the module Counter are not valid: ...`.

### Composition in a test

A test composes the same modules with the `Composer`, with no host and no ASP.NET Core:

```csharp
var services = new ServiceCollection();
var types = new AppTypes(appAssembly: typeof(ConsumerApp).Assembly);
new Composer(new VsaKernel(), types, HostArguments.Read([]), [new CounterMax(max)]).Compose(services);
```

`CounterMax` is an `ISettingsProvider` of the test. See `Tests/CompositionTests.cs`.

## Architecture check

Each build of `Consumer.csproj` runs the rule engine. A finding is a build warning, and the build does not fail on it. The app has 0 findings. To make each finding an error for one build, use `dotnet build Consumer.csproj -p:UmpireCheckMode=Error`.

## Update Umpire

1. Change the `umpire.cli` version in `dotnet-tools.json`, then run `dotnet tool restore`.
2. Run `dotnet umpire update`. It moves the Umpire packages to the version of the tool.
3. Run `dotnet umpire doctor`. It shows each version that is different.
4. Run the build and the tests. If the release is new, use `dotnet restore --no-http-cache` one time.
