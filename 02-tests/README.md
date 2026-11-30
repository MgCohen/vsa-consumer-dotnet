# Tested

This sample shows how a consumer writes custom tests for an Umpire VSA app. The app is the same as `01-minimal`: one feature module `Counter`, one plugin module `Journal` and one Blazor page. The test project `App/Tests/` has four test classes.

## Tests

| Class | Base | What it shows |
|---|---|---|
| `IncrementTests` | `VsaUnitTest` | Two requests give 1, then 2 |
| `CounterPresenterTests` | `VsaUnitTest` | The presenter value follows the request |
| `TestedArchitectureTests` | `VsaArchitectureTest` | The rules of the parts |
| `CompositionTests` | None | The app composes with no web host |

`VsaUnitTest` starts the app on a `LocalHost`, with no HTTP. `Handle` sends a request through the pipeline of the app. `Provider` gives the services of the started app.

```csharp
public sealed class IncrementTests : VsaUnitTest {
    [Test]
    public async Task Each_request_adds_one() {
        var first = await Handle(new IncrementRequest());
        var second = await Handle(new IncrementRequest());

        Assert.That(first.Value, Is.EqualTo(new IncrementResponse(1)));
        Assert.That(second.Value, Is.EqualTo(new IncrementResponse(2)));
    }
}
```

`VsaArchitectureTest` reads the VSA definition with no build. `At` puts a type in a folder. `MayUse` gives the decision of the rules for one use.

## Files

```text
02-tests/
├── Tested.csproj, Tested.slnx, global.json, .umpireconfig
├── App/
│   ├── Program.cs, TestedApp.cs
│   ├── Features/Counter/
│   │   ├── CounterModule.cs
│   │   ├── Infrastructure/CountStore.cs
│   │   ├── Presenters/CounterPresenter.cs
│   │   └── Slices/Increment/  (request, response, handler)
│   ├── Plugins/Journal/
│   │   ├── JournalPlugin.cs
│   │   └── Handlers/Requests/JournaledHandler.cs
│   └── Tests/
│       ├── App.Tests.csproj
│       ├── IncrementTests.cs
│       ├── CounterPresenterTests.cs
│       ├── TestedArchitectureTests.cs
│       └── CompositionTests.cs
└── Views/Pages/CounterPage.razor
```

`global.json` selects Microsoft.Testing.Platform for `dotnet test`. `.umpireconfig` sets `umpire.check.mode = "Error"`, so a rule finding stops the build.

## Build, test and run

The packages come from GitHub Packages. Set the token first.

```bash
export GITHUB_TOKEN=$(gh auth token)
dotnet build Tested.slnx
dotnet test --solution Tested.slnx
dotnet run --project Tested.csproj
```

The Umpire tool also runs the tests: `dotnet tool exec Umpire.Cli@0.2.0-preview.25 -y -- test`. The app runs on `http://localhost:5080`.
