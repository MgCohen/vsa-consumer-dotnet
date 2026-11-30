namespace Consumer.Tests;

using Consumer.Features.Counter;
using Consumer.Features.Counter.Presenters;
using Consumer.Features.Counter.Slices.Increment;
using Consumer.Features.Counter.Slices.Reset;
using Consumer.Host;
using Consumer.Plugins.Journal.Handlers.Requests;
using Microsoft.Extensions.DependencyInjection;
using Umpire.Kernels;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Composition;

public sealed class CompositionTests {
    [Test]
    public async Task The_journal_plugin_writes_each_increment() {
        await using var app = App(max: 3);
        await using var scope = app.CreateAsyncScope();
        var bus = scope.ServiceProvider.GetRequiredService<IBus>();

        await bus.Publish(new IncrementRequest(2));
        await bus.Publish(new IncrementRequest(2));
        await bus.Publish(new IncrementRequest(0));

        Assert.That(app.GetRequiredService<JournalLog>().Lines, Is.EqualTo(new[] {
            "IncrementRequest: Accepted",
            "IncrementRequest: Accepted counter.at_max",
            "IncrementRequest: Rejected counter.amount_not_positive",
        }));
    }

    [Test]
    public async Task The_presenter_gets_the_event_of_its_module() {
        await using var app = App(max: 3);
        await using var scope = app.CreateAsyncScope();
        var counter = scope.ServiceProvider.GetRequiredService<CounterPresenter>();

        await counter.LoadAsync();
        await counter.IncrementAsync(2);

        Assert.That((counter.Value, counter.Max), Is.EqualTo((2, 3)));
    }

    [Test]
    public async Task Another_module_sends_the_Reset_command() {
        await using var app = App(max: 3);
        await using var scope = app.CreateAsyncScope();
        var bus = scope.ServiceProvider.GetRequiredService<IBus>();
        await bus.Publish(new IncrementRequest(2));

        var reset = await bus.Publish(new ResetCommand());

        Assert.That(reset.Value, Is.EqualTo(new ResetResult(2)));
    }

    [Test]
    public void A_setting_that_is_not_valid_stops_the_start() {
        var start = Assert.Throws<InvalidOperationException>(() => App(max: 0));

        Assert.That(start!.Message, Does.Contain("The settings of the module Counter are not valid"));
    }

    static ServiceProvider App(int max) {
        var services = new ServiceCollection();
        var types = new AppTypes(appAssembly: typeof(ConsumerApp).Assembly);
        new Composer(new VsaKernel(), types, HostArguments.Read([]), [new CounterMax(max)]).Compose(services);
        return services.BuildServiceProvider();
    }

    sealed class CounterMax(int max) : ISettingsProvider {
        public TSettings? Get<TSettings>(Module module) where TSettings : class, new() =>
            new CounterSettings { Max = max } as TSettings;
    }
}
