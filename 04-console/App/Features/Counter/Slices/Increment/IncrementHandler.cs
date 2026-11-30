namespace Terminal.Features.Counter.Slices.Increment;

using Microsoft.Extensions.Logging;
using Terminal.Features.Counter.Infrastructure;
using Terminal.Plugins.Journal.Handlers.Requests;
using Umpire.Messages.Contracts;

sealed class IncrementHandler(CountStore store, CountWriter writer, ILogger<IncrementHandler> journal)
    : JournaledHandler<IncrementRequest, IncrementResponse>(journal) {
    protected override Task<Result<IncrementResponse>> HandleJournaledAsync(IEnvelope<IncrementRequest> envelope) {
        for (var i = 0; i < envelope.Message.Times; i++) {
            writer.Write(store.Increment());
        }
        return Task.FromResult<Result<IncrementResponse>>(new IncrementResponse(store.Value));
    }
}
