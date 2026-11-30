namespace Tested.Tests;

using Tested.Features.Counter.Slices.Increment;
using Umpire.Vsa.Testing.Unit;

public sealed class IncrementTests : VsaUnitTest {
    [Test]
    public async Task Each_request_adds_one() {
        var first = await Handle(new IncrementRequest());
        var second = await Handle(new IncrementRequest());

        Assert.That(first.Value, Is.EqualTo(new IncrementResponse(1)));
        Assert.That(second.Value, Is.EqualTo(new IncrementResponse(2)));
    }
}
