namespace Variant.GameFeatures.Clock;

using Microsoft.Extensions.DependencyInjection;
using Umpire.Kernels;
using Variant.GameFeatures.Clock.Systems;

public sealed class ClockModule : Module {
    protected override void Configure(IServiceCollection services) {
        services.AddSingleton<ClockSystem>();
    }
}
