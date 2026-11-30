namespace Tested.Tests;

using Microsoft.Extensions.DependencyInjection;
using Tested.Features.Counter.Presenters;
using Tested.Host;
using Umpire.Kernels;
using Umpire.Vsa.Composition;

public sealed class CompositionTests {
    [Test]
    public async Task The_app_composes_with_no_web_host() {
        var services = new ServiceCollection();
        new Composer(new VsaKernel(), new AppTypes(appAssembly: typeof(TestedApp).Assembly), HostArguments.Read([]), [])
            .Compose(services);
        await using var app = services.BuildServiceProvider();
        await using var scope = app.CreateAsyncScope();

        var counter = scope.ServiceProvider.GetRequiredService<CounterPresenter>();
        await counter.IncrementAsync();

        Assert.That(counter.Value, Is.EqualTo(1));
    }
}
