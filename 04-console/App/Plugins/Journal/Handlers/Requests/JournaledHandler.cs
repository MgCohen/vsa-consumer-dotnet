namespace Terminal.Plugins.Journal.Handlers.Requests;

using Microsoft.Extensions.Logging;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Contracts.Requests;
using Umpire.Vsa.Handlers.Requests;

public abstract class JournaledHandler<TRequest, TResponse>(ILogger journal) : RequestHandler<TRequest, TResponse>
    where TRequest : class, IRequest<TResponse>
    where TResponse : IResponse {
    public sealed override async Task<Result<TResponse>> HandleAsync(IEnvelope<TRequest> envelope) {
        var result = await HandleJournaledAsync(envelope);
        journal.LogInformation("Journal: {Request} gave {Outcome}", typeof(TRequest).Name,
            result.IsSuccess ? result.Value : result.Error);
        return result;
    }

    protected abstract Task<Result<TResponse>> HandleJournaledAsync(IEnvelope<TRequest> envelope);
}
