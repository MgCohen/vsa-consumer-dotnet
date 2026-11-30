namespace Variant.Features.Counter.Slices.Increment;

using Microsoft.Extensions.Logging;
using Variant.Features.Counter.Infrastructure;
using Variant.Plugins.Journal.Handlers.Requests;
using Umpire.Messages.Contracts;

sealed class IncrementHandler(CountStore store, ILogger<IncrementHandler> journal)
    : JournaledHandler<IncrementRequest, IncrementResponse>(journal) {
    protected override Task<Result<IncrementResponse>> HandleJournaledAsync(IEnvelope<IncrementRequest> envelope) =>
        Task.FromResult<Result<IncrementResponse>>(new IncrementResponse(store.Increment()));
}
