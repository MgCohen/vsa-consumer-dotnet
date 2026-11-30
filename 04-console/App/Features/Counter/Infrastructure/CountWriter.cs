namespace Terminal.Features.Counter.Infrastructure;

public sealed class CountWriter {
    public void Write(int value) => Console.WriteLine($"Count: {value}");
}
