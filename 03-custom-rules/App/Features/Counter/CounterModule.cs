namespace Ruled.Features.Counter;

using Microsoft.Extensions.DependencyInjection;
using Ruled.Features.Counter.Infrastructure;
using Umpire.Kernels;

public sealed class CounterModule : Module {
    protected override void Configure(IServiceCollection services) {
        services.AddSingleton<CountStore>();
    }
}
