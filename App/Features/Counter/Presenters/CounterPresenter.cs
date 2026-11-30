namespace Consumer.Features.Counter.Presenters;

using Consumer.Features.Counter.Slices.GetCount;
using Consumer.Features.Counter.Slices.Increment;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Handlers.Events;
using Umpire.Vsa.Presenters;

public sealed class CounterPresenter(IBus bus) : Presenter(bus), IIntegrationEventHandler<CounterIncremented> {
    public int Value { get; private set; }
    public int Max { get; private set; }
    public OpState Load { get; } = new();
    public OpState Increment { get; } = new();

    public Task LoadAsync() => Run(Load, async () => {
        var count = await Bus.Publish(new GetCountRequest());
        if (count.IsSuccess) {
            (Value, Max) = (count.Value.Value, count.Value.Max);
        }
        return count.Error;
    });

    public Task IncrementAsync(int amount) => Run(Increment, async () =>
        (await Bus.Publish(new IncrementRequest(amount))).Error);

    public Task<Result<Unit>> HandleAsync(IEnvelope<CounterIncremented> envelope) {
        (Value, Max) = (envelope.Message.Value, envelope.Message.Max);
        return Task.FromResult<Result<Unit>>(Unit.Value);
    }
}
