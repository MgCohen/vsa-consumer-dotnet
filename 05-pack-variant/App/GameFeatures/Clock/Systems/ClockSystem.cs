namespace Variant.GameFeatures.Clock.Systems;

using Variant.GameFeatures.Clock.Components;
using Variant.Packs.Game.Kernel.Domain;

public sealed class ClockSystem : GameSystem {
    public Time Current { get; private set; } = new(0);

    public override void Tick() {
        Current = Current with { Ticks = Current.Ticks + 1 };
    }
}
