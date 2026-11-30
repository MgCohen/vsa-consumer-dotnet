namespace Tested.Tests;

using Microsoft.Extensions.DependencyInjection;
using Tested.Features.Counter.Presenters;
using Umpire.Vsa.Testing.Unit;

public sealed class CounterPresenterTests : VsaUnitTest {
    [Test]
    public async Task The_value_follows_the_request() {
        using var scope = Provider.CreateScope();
        var counter = scope.ServiceProvider.GetRequiredService<CounterPresenter>();

        await counter.IncrementAsync();
        await counter.IncrementAsync();

        Assert.That(counter.Value, Is.EqualTo(2));
        Assert.That(counter.Increment.Error, Is.Null);
    }
}
