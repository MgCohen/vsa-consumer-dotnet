namespace Minimal.Features.Counter.Presenters;

using Minimal.Features.Counter.Slices.Increment;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Presenters;

public sealed class CounterPresenter(IBus bus) : Presenter(bus) {
    public int Value { get; private set; }
    public OpState Increment { get; } = new();

    public Task IncrementAsync() => Run(Increment, async () => {
        var result = await Bus.Publish(new IncrementRequest());
        if (result.IsSuccess) {
            Value = result.Value.Value;
        }
        return result.Error;
    });
}
