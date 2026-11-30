namespace Tested.Tests;

using Tested.Features.Counter.Infrastructure;
using Tested.Host;
using Tested.Plugins.Journal.Handlers.Requests;
using Umpire.Architecture;
using Umpire.Vsa.Testing.Unit;

public sealed class TestedArchitectureTests : VsaArchitectureTest {
    [Test]
    public void The_app_class_binds_to_the_app_root() {
        Assert.That(At<TestedApp>("App").Part, Is.EqualTo("App"));
    }

    [Test]
    public void A_view_does_not_use_the_infrastructure_of_a_module() {
        var view = At("Views");
        var store = At<CountStore>(Feature("Counter") + "/Infrastructure");

        Assert.That(MayUse(view, store).Permission, Is.EqualTo(Permission.Deny));
    }

    [Test]
    public void The_journal_handler_base_is_a_request_handler_of_the_plugin() {
        var handler = At(typeof(JournaledHandler<,>), Plugin("Journal") + "/Handlers/Requests");

        Assert.That(handler.Part, Is.EqualTo("Handlers.Requests"));
    }
}
