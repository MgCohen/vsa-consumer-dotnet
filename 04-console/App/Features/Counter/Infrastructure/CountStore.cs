namespace Terminal.Features.Counter.Infrastructure;

public sealed class CountStore {
    int value;

    public int Value => Volatile.Read(ref value);

    public int Increment() => Interlocked.Increment(ref value);
}
