namespace Consumer.Features.Counter;

public sealed class CounterSettings {
    public const int Limit = 1_000;

    public int Max { get; set; } = 10;
}
