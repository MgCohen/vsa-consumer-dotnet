# Migration to Umpire 0.2.0-preview.25

The migration stops at one blocker. The build passes with 0 compile errors and 3 engine warnings. The tests give 2 passes and 7 failures: all 7 failures have one cause, the pipeline of the Journal plugin (B1).

| Item | Value |
|---|---|
| From | Umpire 0.1.0 |
| To | Umpire 0.2.0-preview.25 (vsa-template `main` 9eb4297a) |
| Branch | `migrate/preview.25` |
| Restore | Passes. `GITHUB_TOKEN` from 1Password. No cache clear was necessary |
| `dotnet umpire doctor` | `OK: all use Umpire 0.2.0-preview.25.` |
| Build (`Consumer.slnx`) | 0 errors. Engine: 0 errors, 3 warnings |
| Tests | 9 total, 2 pass, 7 fail |

## Status of the migration

```mermaid
flowchart LR
    A[Versions and packages] --> B[API renames]
    B --> C[Folder layout]
    C --> D[Settings in .umpireconfig]
    D --> E[Tests]
    E --> X[B1: Journal pipeline]
    X -.-> F[PR]
```

Steps A to E are done. B1 stops the work. B2 is a decision that is necessary before the CI check can be strict again.

## Package and tool changes

| File | 0.1.0 | 0.2.0-preview.25 |
|---|---|---|
| `global.json` | `msbuild-sdks` `Umpire.Sdk` | No Umpire entry. The SDK is removed |
| `Consumer.csproj` | `Sdk="Microsoft.NET.Sdk.Web"` with `<Sdk Name="Umpire.Sdk" />` | `Microsoft.NET.Sdk.Web`, `TargetFramework`, `Nullable`, `ImplicitUsings` |
| `Consumer.csproj` | `Umpire.Vsa.Hosts.Web`, `Umpire.Vsa.Views` | `Umpire.Web` |
| `Consumer.csproj` | `Umpire.Engine.Build` | `Umpire.Engine` (`PrivateAssets="all"`) |
| `Tests/App.Tests.csproj` | `Umpire.Vsa.Testing.Unit` | `Umpire.Testing` |
| `dotnet-tools.json` | `umpire.cli` 0.1.0 | `umpire.cli` 0.2.0-preview.25 |

## Fixes

Each fix has a clear replacement in the vsa-template docs or in the output of `umpire new app` 0.2.0-preview.25.

| Area | 0.1.0 shape | 0.2.0-preview.25 shape |
|---|---|---|
| App class | `App<Vsa<WebVsaHost>>`, `Umpire.Kernel` | `App<VsaKernel>`, `Umpire.Kernels`, `Umpire.Vsa.Composition` |
| Entry | `new ConsumerApp().Run(args)` | `await AppBuilder<ConsumerApp>.WithHost(new WebHost(args)).Run()` |
| Handlers | `HandleAsync(Envelope<T>)` | `HandleAsync(IEnvelope<T>)` |
| Bus | `IBus.Send`, `ICommandSender.SendAsync` | `IBus.Publish` (`Umpire.Messages.Contracts`) |
| Event publish | `IIntegrationEventPublisher.PublishAsync` | `IBus.Publish` |
| Presenter event | `IPresenterEvent<T>.OnEventAsync` | `IIntegrationEventHandler<T>.HandleAsync(IEnvelope<T>)` |
| Module root | `public override Configure` | `protected override Configure` |
| Settings check | `[Range]` data annotations | `protected override Validate(settings)` |
| Settings source | `appsettings.json`, `Modules:<Name>` | `.umpireconfig`, table `[<Name>]` |
| Views root | `ViewsRoot` in `Umpire.Vsa.Views` | `ViewsRoot` in `Umpire.Hosts.Web` |
| Test composition | `new Vsa<VsaHost>().CreateHost().Compose(...)` | `new Composer(new VsaKernel(), types, HostArguments.Read([]), [settings]).Compose(services)` |
| Member order | Not checked | `UMP010105`: the helper method moves below the tests |

### Folder layout

The VSA definition binds `App/` as the app root and `Views/` as the views root. The 0.1.0 folders gave `UMP020202` for each type. The files moved with `git mv`:

| 0.1.0 path | 0.2.0-preview.25 path |
|---|---|
| `Features/` | `App/Features/` |
| `Plugins/` | `App/Plugins/` |
| `App/Views/` | `Views/` |
| `App/Host/ConsumerApp.cs`, `Program.cs` | `App/ConsumerApp.cs`, `App/Program.cs` |

The namespaces `Consumer.App.Host` and `Consumer.App.Views` became `Consumer.Host` and `Consumer.Views`, the same as the `umpire new app` output. `Tests/` stays in the repository root. The new `.umpireconfig` file also removes `UMP030306` (a block with 2 projects and no `.umpireconfig`).

The architecture test asserts the new parts: `At<ConsumerApp>("App").Part` is `App`, and the views root is `Views`.

## Blockers

### B1: a pipeline on a base type that is not a message

`JournalPlugin` adds a pipeline for each request that derives from `Journaled`. In 0.2.0-preview.25, `AddPipeline` refuses this type, and each composition of the app fails.

```text
System.ArgumentException: Consumer.Plugins.Journal.Contracts.Requests.Journaled is not a message,
so it has no pipeline on the bus. A pipeline type implements IMessage<TResponse>, or it is an open
generic message type, for example IRequest<>. (Parameter 'builder')
   at Consumer.Plugins.Journal.JournalPlugin.Configure(...) in App/Plugins/Journal/JournalPlugin.cs:13
```

```csharp
public abstract record Journaled;
services.AddPipeline(new PipelineBuilder<Journaled>()
    .HandlersOf(typeof(RequestHandler<,>))
    .AfterStep<WriteJournal>());
```

Cause: `Journaled` is a plain base record. `IncrementRequest` derives from it and implements `IRequest<IncrementResponse>`. A pipeline type must implement `IMessage<TResponse>` or be an open generic message type. The docs give no replacement for a pipeline on a marker base.

Effect: 7 of 9 tests fail: the 4 composition tests and the 3 unit tests, because `VsaUnitTest` composes the app with all modules.

| Option | Change | Risk |
|---|---|---|
| 1. Generic message base | `Journaled<TResponse> : IRequest<TResponse>`, pipeline on the open type `Journaled<>`. This matches the `JournalStep<TResult> : ICommand<TResult>` base that `umpire add plugin` writes. Also removes the `UMP020201` warning on `Journaled` | Not checked: `PipelineBuilder` support for an open generic of the app, and the type of `AfterStep<T>` |
| 2. Pipeline on `IRequest<>` | The journal writes each request, not only the journaled requests | Changes the behavior of the sample |
| 3. Change in vsa-template | Let `PipelineBuilder<T>` accept a base type that only message types derive from | Out of scope of this repository |

### B2: no baseline file for the accepted findings

The 0.1.0 build failed on each finding, and `umpire-baseline.txt` held the accepted findings. The baseline file is removed in vsa-template (#347). The default check mode gives warnings, so the build passes, but the CI check is not strict.

The 3 remaining findings are the 0.1.0 baseline entries for the Journal plugin:

```text
UMP020201 Journaled is in Contracts.Requests, but it is not IRequest`1 or IResponse.
UMP020201 JournalLog is in Handlers.Requests, but it is not RequestHandler`2.
UMP020201 WriteJournal is in Handlers.Requests, but it is not RequestHandler`2.
```

The 0.1.0 validator findings (`UMP020101` on `IncrementValidator.cs`) do not occur in 0.2.0-preview.25.

| Option | Change |
|---|---|
| 1. Keep the Warn mode | No change. A new finding does not fail CI |
| 2. Error mode and a severity entry | `umpire.check.mode = "Error"` and `umpire.UMP020201.severity = "warning"` in `.umpireconfig`. The rule is a warning for the full block |
| 3. Move the Journal types | Put `JournalLog` and `WriteJournal` in parts that accept them, after B1. Then use the Error mode with no exception |

`umpire-baseline.txt` stays in the branch until this decision.

## Work that is not done

- `AGENTS.md` and `README.md` describe the 0.1.0 layout, packages and settings. They need a rewrite after B1 and B2.
- `umpire-baseline.txt` is not used by 0.2.0-preview.25 (B2).
- The CI workflow in `.github/` is not examined.
- The app was not started with `dotnet run`.
