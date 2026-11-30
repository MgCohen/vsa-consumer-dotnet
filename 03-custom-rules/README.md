# 03-custom-rules

The app of `01-minimal`, with changes to the rules. It changes rule values and severities in `.umpireconfig`. It adds one custom architecture rule in a `Definition/` project. Each build runs the analyzers and the architecture check, and an error stops the build.

## Two levels of rules

| Level | File | Changes |
|---|---|---|
| Analyzer rules (`UMP01xxxx`) | `.umpireconfig` | Values and severities of the code rules |
| Architecture rules (`UMP02xxxx`) | `Definition/RuledArchitecture.cs` | The uses that the definition permits |

## Files

| File | Part | Shows |
|---|---|---|
| `.umpireconfig` | Umpire settings | Check mode, rule values, one severity |
| `Definition/Ruled.Definition.csproj` | Definition project | Package `Umpire.Vsa.Definition` |
| `Definition/RuledArchitecture.cs` | Architecture class | The custom rule |
| `Ruled.slnx` | Solution | The root project and the definition project |
| `App/` | Runtime code | The same code as `01-minimal` |
| `Views/Pages/CounterPage.razor` | View | Shows the value and the button |

The app class `RuledApp` does not name the definition. The check finds the definition in `Definition/`. The root project does not compile `Definition/`, and the app does not reference it.

## Config values

```toml
umpire.check.mode = "Error"

umpire.UMP010101.max = 140
umpire.UMP010102.max = 15
umpire.UMP010106.severity = "error"
```

| Key | Value | Reason |
|---|---|---|
| `umpire.check.mode` | `"Error"` | An architecture finding stops the build |
| `umpire.UMP010101.max` | `140` | Permits lines longer than the default 120 |
| `umpire.UMP010102.max` | `15` | A method stays small |
| `umpire.UMP010106.severity` | `"error"` | A comment stops the build. The names hold the information |

The default severity of an analyzer rule is warning. The check mode does not change it. Only `umpire.<ID>.severity` makes an analyzer rule an error.

## Custom rule

```csharp
public sealed class RuledArchitecture : VsaArchitecture {
    protected override void Rules(RuleBook rules) {
        rules.For<Presenters>().And<Infrastructure>().Under<Feature>().Denies<Plugin>();
    }
}
```

The rule: the presenters and the infrastructure of a feature module must not use a plugin module. Only the handlers of a feature use the `Journal` plugin. Reason: a plugin holds the base types of the handler pipeline, so other layers do not need it.

The default VSA rules permit a use of a plugin layer by the same layer of a feature (`UseSameConcept`). The custom rule removes this permission for presenters and infrastructure. The engine calls `Rules` of each level from the base down, so the custom rule wins. Do not call `base.Rules` (`UMP010107`).

## Break the rule

1. Add a plugin infrastructure type, `App/Plugins/Journal/Infrastructure/JournalClock.cs`:
   ```csharp
   namespace Ruled.Plugins.Journal.Infrastructure;

   public sealed class JournalClock {
       public DateTimeOffset Now => DateTimeOffset.UtcNow;
   }
   ```
2. Give `CountStore` a constructor parameter `JournalClock clock`, and use `clock.Now` in `Increment`.
3. Build: `dotnet build Ruled.slnx`.

What you see when you break the rule:

```text
C:\Dev\vsa-consumer-dotnet\03-custom-rules\App\Features\Counter\Infrastructure\CountStore.cs(5,32): error UMP020101: CountStore in Infrastructure (App/Features/Counter/Infrastructure) uses JournalClock in Infrastructure (App/Plugins/Journal/Infrastructure): the rule "Presenters Under<Feature> and Infrastructure Under<Feature> denies Plugin" denies it. Remove the use, or change the rule in Rules. [C:\Dev\vsa-consumer-dotnet\03-custom-rules\Ruled.csproj]
  umpire-engine: 1 errors, 0 warnings, 668 ms.
```

With the default `VsaArchitecture`, the same code builds with 0 findings. Remove the two changes to make the build pass again.

## Build and run

1. Set the token: `export GITHUB_TOKEN=$(gh auth token)`.
2. Build: `dotnet build Ruled.slnx`. The last engine line is `umpire-engine: 0 errors, 0 warnings`.
3. Run: `dotnet run --project Ruled.csproj`.
4. Open http://localhost:5080 and click **Add 1**. The log shows `Journal: IncrementRequest gave IncrementResponse { Value = 1 }`.
