namespace Variant.Packs.Game.Definition;

using Umpire.Architecture;
using Umpire.Architecture.Traits;
using Umpire.Kernels.Blocks;
using Umpire.Vsa.Definition;
using Variant.Packs.Game.Kernel;
using Variant.Packs.Game.Kernel.Domain;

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
