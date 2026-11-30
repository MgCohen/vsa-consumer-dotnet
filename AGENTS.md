# AGENTS.md

Instructions for AI coding agents (and humans) working in Consumer. Consumer uses Umpire with the VSA pack: Vertical Slice Architecture with one folder for each module.

## Layout

| Path             | Purpose                                                              |
|------------------|----------------------------------------------------------------------|
| `Consumer.csproj` | The one root project. It compiles `App/` and `Views/` |
| `App/`           | The runtime code. `App/Program.cs` runs `await AppBuilder<ConsumerApp>.WithHost(new WebHost(args)).Run()`. The app class `ConsumerApp : App<VsaKernel>` names the kernel. The builder starts the app, and it finds the modules and the views |
| `App/Features/<Name>/`| One feature module: its module class, `Domain/`, `Infrastructure/`, `Presenters/` and `Slices/<Slice>/` |
| `App/Plugins/<Name>/`| One plugin module: a base of the same layers in each module. It has one folder for each layer, and no `Slices/` |
| `Views/`         | The Blazor views. Each module has its page in `Views/Pages/`     |
| `Tests/`         | A nested project: the unit, composition and architecture tests   |
| `.umpireconfig`  | The Umpire file (TOML): the anchor of `artifacts~/`, the rule values and the module settings |

The app has one root project. A module, a slice or a plugin needs no project: add only its files. A nested project (for example `Tests/`) is optional, and the root project does not compile its folder. The folders select the layers, and the rule engine checks each use against the VSA definition after the build.

Each namespace starts with `Consumer` and follows the folders under `App/`, for example `Consumer.Features.Billing.Slices.CreateInvoice`. The app class and `Program.cs` use the namespace `Consumer.Host`, and the views use `Consumer.Views`. Put the `using` directives inside the namespace. Then a VSA type wins over a namespace of the app with the same name, for example `App` or `Views`. This is a guideline, not an enforced rule.

Write the input of a request or a command, and the output of its response or result, as record parameters. Each module class registers the services of its module in `protected override void Configure`, for example its repository: `services.AddScoped<IRepository<Order, OrderId>, OrderRepository>();`. A module class with settings checks them in `protected override IEnumerable<string> Validate(TSettings settings)`.

A command goes from one module to another module. It has one handler and one result. A module sends it with `IBus.Publish(command)`. The command is `<Name>Command`, its result `<Name>Result` and its handler `<Name>Handler`, in `Slices/<Name>/`.

`Domain/Shared/` is the published domain of a module. Other modules read its types, for example the keys in a command. A type there is immutable and holds data only, with no methods. The rest of `Domain/` stays private to the module. A published domain uses only its own module. The messages, handlers and presenters of a module can use the published domain of all modules.

A plugin module is for base types of the app, as the framework is the base of each layer: for example the request base in `App/Plugins/Journal/Contracts/Requests/Journaled.cs`. A plugin module has the layout of the framework: one folder for each layer, for example `Contracts/Requests/` and `Infrastructure/`, and no `Slices/`. Each layer of each module can use the same layer of each plugin module. A plugin module never uses a module. Its module class inherits `Plugin` or `Plugin<TSettings>`. The host configures the plugin modules first.

## Commands

Use the `umpire` tool to add code. It writes only new files, and it does not write over a file.

```bash
dotnet tool restore                             # one time, after a new clone
dotnet umpire add module <Name>                 # the module class, a status request and a page
dotnet umpire add request <Name> -m <Module>    # a request, its response and its handler
dotnet umpire add command <Name> -m <Module>    # a command, its result and its handler
dotnet umpire add plugin <Name>                 # a plugin module with a base command
dotnet umpire doctor                            # the tool and the Umpire packages have one version
dotnet test --solution Consumer.slnx            # the tests
```

The rule engine checks each type against the VSA definition after each build of the root project. The package `Umpire.Engine` of the root project holds the engine. A finding is a build warning: the app keeps the `Warn` mode, and the build does not fail on a finding. Fix each finding. The test project does not check the architecture.

| Code | Finding |
|---|---|
| `UMP020101` | A use that the definition denies |
| `UMP020201` | A type that is not the type of its part |
| `UMP020202` | A type in a folder that the definition does not have |

| Switch | Effect |
|---|---|
| `-p:UmpireCheck=false` | No check in this build |
| `-p:UmpireCheckMode=Error` | Each finding of this build is an error |

`.umpireconfig` is TOML. The top-level keys are the rule values, for example `umpire.UMP010101.max = 140`. A table with the name of a module holds its settings, for example `[Counter]`. A string needs quotes.

All build output goes to `artifacts~/` in the app folder (`Directory.Build.props`). No `bin/` or `obj/` folder is next to the code. To get a clean build, delete `artifacts~/`.

The Umpire packages come from GitHub Packages. Set `GITHUB_TOKEN` before a restore, for example to the output of `gh auth token`.

To update Umpire, change the version in `dotnet-tools.json`, then run `dotnet tool restore` and `dotnet umpire update`. Then run `dotnet umpire doctor`.

## Core principles

- **Organize by slice, not by layer.** Each slice is one folder, `Slices/<Slice>/`, with its request, response, events and handler. A slice has one kind of handler.
- **Modules are independent.** A module uses another module only through its contracts and its published domain.
- **Keep shared code small.** Share code only when two or more slices need it.
- **No comments in C# code** (`UMP010106`). Put the information in a name: a type, a member, a variable or a test.
