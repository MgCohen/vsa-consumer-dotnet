namespace Consumer.Plugins.Journal.Infrastructure;

using Umpire.Messages.Contracts;
using Umpire.Messages.Handlers;

public sealed class WriteJournal(JournalLog log) : AfterStep {
    public override Task AfterAsync(Envelope envelope) {
        var error = envelope.Error ?? envelope.Result?.Error;
        var outcome = error is null ? envelope.State.ToString() : $"{envelope.State} {error.Code}";
        log.Write($"{envelope.Message.GetType().Name}: {outcome}");
        return Task.CompletedTask;
    }
}
