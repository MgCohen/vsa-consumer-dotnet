# Migration to Umpire 0.2.0-preview.25

The app builds and passes all tests on Umpire 0.2.0-preview.25. The rule engine gives 0 findings. The two blockers B1 and B2 have a decision from the user, and the branch applies both.

| Item | Value |
|---|---|
| From | Umpire 0.1.0 |
| To | Umpire 0.2.0-preview.25 (vsa-template `main` 9eb4297a) |
| Branch | `migrate/preview.25` |
| Restore | Passes. `GITHUB_TOKEN` from 1Password. No cache clear was necessary |
| `dotnet umpire doctor` | `OK: all use Umpire 0.2.0-preview.25.` |
| Build (`Consumer.slnx`) | 0 errors, 0 warnings. Engine: 0 errors, 0 warnings |
| Tests | 9 total, 9 pass |

## Steps of the migration

```mermaid
flowchart LR
    A[Versions and packages] --> B[API renames]
    B --> C[Folder layout]
    C --> D[Settings in .umpireconfig]
    D --> E[B1: Journal pipeline]
    E --> F[B2: Warn mode]
    F --> G[Docs]
```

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
| Module class | `public override Configure` | `protected override Configure` |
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

The namespaces `Consumer.App.Host` and `Consumer.App.Views` became `Consumer.Host` and `Consumer.Views`, the same as the `umpire new app` output. `Tests/` stays in the repository root. The `.umpireconfig` file also removes `UMP030306` (a block with 2 projects and no `.umpireconfig`).

## Blockers and decisions

| Blocker | Decision of the user | State |
|---|---|---|
| B1: a pipeline on a base type that is not a message | Option 1: a generic message base | Done |
| B2: no baseline file for the accepted findings | Keep the Warn mode, fix the warnings | Done: 0 findings |

### B1: a pipeline on a base type that is not a message

In 0.2.0-preview.25, `AddPipeline` refuses a pipeline type that is not a message. The plain base record `Journaled` stopped each composition of the app, and 7 of 9 tests failed:

```text
System.ArgumentException: Consumer.Plugins.Journal.Contracts.Requests.Journaled is not a message,
so it has no pipeline on the bus. A pipeline type implements IMessage<TResponse>, or it is an open
generic message type, for example IRequest<>. (Parameter 'builder')
```

The fix makes the base an open generic message type:

```csharp
public abstract record Journaled<TResponse> : IRequest<TResponse> where TResponse : IResponse;

public sealed record IncrementRequest(int Amount) : Journaled<IncrementResponse> { ... }

services.AddPipeline(new PipelineBuilder(typeof(Journaled<>))
    .HandlersOf(typeof(RequestHandler<,>))
    .SingleHandler()
    .EndsRun()
    .CallsRequestHandlers()
    .AfterStep<WriteJournal>());
```

| Item | Reason |
|---|---|
| `where TResponse : IResponse` | `IRequest<TResponse>` has this constraint |
| `SingleHandler`, `EndsRun`, `CallsRequestHandlers` | The shape of the default request pipeline (`AddRequestHandlers`). Without `CallsRequestHandlers`, each request fails with `Fault`: "The pipeline of Journaled`1 has no call for IncrementHandler" |
| `WriteJournal : AfterStep` | `AfterStep<TMessage>` needs a closed type. The untyped `AfterStep` gets the `Envelope` of each message |

A pipeline on a base type that is not a message (option 3 of B1) is an idea for a vsa-template issue. This repository does not change for it.

### B2: no baseline file for the accepted findings

vsa-template does not read `umpire-baseline.txt` (#347), so the branch deletes it. The app keeps the default Warn mode: a finding is a build warning, and the build does not fail on it.

The 0.1.0 baseline held 3 `UMP020201` findings on the Journal plugin. These moves remove them:

| Type | 0.1.0 folder | 0.2.0-preview.25 folder |
|---|---|---|
| `Journaled<TResponse>` | `Contracts/Requests/` | `Contracts/Requests/`: it is an `IRequest<>` |
| `JournalLog` | `Handlers/Requests/` | `Infrastructure/` |
| `WriteJournal` | `Handlers/Requests/` | `Infrastructure/` |

In `Handlers/`, `WriteJournal` gave 5 `UMP020101` findings: the `Handlers` layer of a plugin cannot use `Envelope` or `Infrastructure/`. In `Infrastructure/`, it gives none.

The 0.1.0 validator findings (`UMP020101` on `IncrementValidator.cs`) do not occur in 0.2.0-preview.25.

## Docs

| File | Content |
|---|---|
| `AGENTS.md` | The 0.2.0 layout, the module class API, the Warn mode, the update steps |
| `README.md` | The composition root, the plugin pipeline, the settings, the test composition |
| `.github/workflows/ci.yml` | The comment names `Umpire.Engine` |

## Run check

`dotnet run --project Consumer.csproj` starts the web host. `GET /counter` gives 200, and `POST /api/counter/increment` with `{"amount":2}` gives `{"value":2}`.
