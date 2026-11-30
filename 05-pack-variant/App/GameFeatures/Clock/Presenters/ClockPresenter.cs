namespace Variant.GameFeatures.Clock.Presenters;

using Umpire.Messages.Contracts;
using Umpire.Vsa.Presenters;
using Variant.GameFeatures.Clock.Systems;

public sealed class ClockPresenter(IBus bus, ClockSystem clock) : Presenter(bus) {
    public int Ticks => clock.Current.Ticks;

    public void Tick() => clock.Tick();
}
