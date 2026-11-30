# 05-pack-variant

An Umpire VSA web app with its own architecture: the pack variant `Game`. The pack keeps all VSA rules and adds the module kind `GameFeature`. The app has 1 feature module, 1 plugin module, 1 `GameFeature` module and 1 view. Each build runs the architecture check, and a finding stops the build.

## What a pack variant is

A pack variant is a pack in the app folder `App/Packs/<Name>/`. Its architecture inherits `VsaArchitecture` and only adds parts and rules. The app class selects the variant through the kernel of the pack.

```mermaid
flowchart LR
    App["Variant.csproj"] -->|references| Kernel["Game.Kernel"]
    Definition["Game.Definition"] -->|references| Kernel
    App -.->|builds first| Definition
```

| Project | Contains | Used at |
|---|---|---|
| `Game.Kernel` | `GameKernel`, the base `GameSystem` | Run time |
| `Game.Definition` | `GameArchitecture`, the concept records | Check time |

The app class names the kernel:

```csharp
public class VariantApp : App<GameKernel>;
```

## The module kind `GameFeature`

A `GameFeature` module is in `App/GameFeatures/<Name>/`. It has 3 layers.

| Layer | Contains |
|---|---|
| `Components/` | Immutable data records |
| `Systems/` | Classes that derive from `GameSystem` |
| `Presenters/` | Presenters for the views |

```csharp
public sealed class GameArchitecture : VsaArchitecture<GameKernel> {
    protected override void Define(Part root, Part kernel) {
        var game = root.AddGroup<GameFeature>();
        game.Add<Components>();
        game.Add<Systems>().OfType<GameSystem>();
        game.Add<Presenters>();
    }

    protected override void Rules(RuleBook rules) {
        rules.For<Components>().Are<Immutable>();
        rules.For<Systems>().Uses<Components>().And<Pack>();
        rules.For<Presenters>().Under<GameFeature>().Uses<Systems>().And<Components>();
        rules.For<GameFeature>(Depth.Self).Uses<GameFeature>(Access.Internal);
        rules.For<GameFeature>().Has<Systems>().AtLeast(1);
    }
}
```

| Rule | Effect |
|---|---|
| `OfType<GameSystem>()` | Each class in `Systems/` derives from `GameSystem` |
| `Are<Immutable>()` | Each type in `Components/` is immutable |
| `Systems` uses `Components`, `Pack` | A system reads components and the pack bases |
| `Presenters` uses `Systems`, `Components` | A presenter of a `GameFeature` calls its systems |
| `GameFeature` uses `GameFeature` (internal) | The module class registers its own systems |
| `Has<Systems>().AtLeast(1)` | Each `GameFeature` module has a system |

The base VSA rules also apply. For example, one `GameFeature` module does not use another one, and a view uses only presenters.

## Flow of the page

```mermaid
flowchart LR
    V[CounterPage] --> P[CounterPresenter]
    P -->|IBus| H[IncrementHandler]
    H -->|derives from| J[JournaledHandler]
    V --> C[ClockPresenter]
    C --> S[ClockSystem]
    S -->|derives from| G[GameSystem]
```

## Files

```
05-pack-variant/
├─ Variant.csproj, Variant.slnx, .umpireconfig
├─ App/
│  ├─ Program.cs
│  ├─ VariantApp.cs                      App<GameKernel>
│  ├─ Features/Counter/                  feature module, as in 01-minimal
│  ├─ Plugins/Journal/                   plugin module, as in 01-minimal
│  ├─ GameFeatures/Clock/                GameFeature module
│  │  ├─ ClockModule.cs                  registers ClockSystem
│  │  ├─ Components/Time.cs              record Time(int Ticks)
│  │  ├─ Systems/ClockSystem.cs          ClockSystem : GameSystem
│  │  └─ Presenters/ClockPresenter.cs    Ticks and Tick() for the page
│  └─ Packs/Game/
│     ├─ Kernel/                         GameKernel, Domain/GameSystem.cs
│     └─ Definition/                     GameArchitecture, GameFeature, Components, Systems
└─ Views/Pages/CounterPage.razor         counter and clock
```

The other files come from `umpire new app` and `umpire add pack` with no change. `AGENTS.md` is the generated file of the tool.

## Build and run

1. Set the token: `export GITHUB_TOKEN=$(gh auth token)`.
2. Build: `dotnet build Variant.slnx`. The last engine line is `umpire-engine: 0 errors, 0 warnings`.
3. Run: `dotnet run`.
4. Open http://localhost:5080. Click **Add 1** for the counter. Click **Tick** for the clock.

## See a rule error

Remove the base type `GameSystem` from `ClockSystem`, and change `public override void Tick()` to `public void Tick()`. Then build. The build fails with this finding:

```
App\GameFeatures\Clock\Systems\ClockSystem.cs(6,21): error UMP020201: ClockSystem is in Systems (App/GameFeatures/Clock/Systems), but it is not GameSystem. Move it, or change its base type.
```
