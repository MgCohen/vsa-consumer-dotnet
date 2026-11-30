namespace Ruled.Definition;

using Umpire.Architecture;
using Umpire.Vsa.Definition;

public sealed class RuledArchitecture : VsaArchitecture {
    protected override void Rules(RuleBook rules) {
        rules.For<Presenters>().And<Infrastructure>().Under<Feature>().Denies<Plugin>();
    }
}
