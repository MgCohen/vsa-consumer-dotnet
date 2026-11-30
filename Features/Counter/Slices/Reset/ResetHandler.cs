namespace Consumer.Features.Counter.Slices.Reset;

using Consumer.Features.Counter.Domain;
using Umpire.Messages.Contracts;
using Umpire.Vsa.Handlers.Commands;
using Umpire.Vsa.Infrastructure;

sealed class ResetHandler(IRepository<Tally, TallyId> tallies) : CommandHandler<ResetCommand, ResetResult> {
    static readonly Error NotFound = new("counter.not_found", "The counter does not exist.");

    public override async Task<Result<ResetResult>> HandleAsync(IEnvelope<ResetCommand> envelope) {
        if (await tallies.GetAsync(TallyId.Main, envelope.Cancellation) is not { } tally) {
            return NotFound;
        }
        var previous = tally.Reset();
        tallies.Add(tally);
        await tallies.SaveChangesAsync(envelope.Cancellation);
        return new ResetResult(previous);
    }
}
