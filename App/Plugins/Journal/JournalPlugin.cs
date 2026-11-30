namespace Consumer.Plugins.Journal;

using Consumer.Plugins.Journal.Contracts.Requests;
using Consumer.Plugins.Journal.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Umpire.Messages.Handlers;
using Umpire.Vsa.Composition;
using Umpire.Vsa.Handlers.Requests;

public sealed class JournalPlugin : Plugin<JournalSettings> {
    protected override void Configure(IServiceCollection services, JournalSettings settings) {
        services.AddSingleton(new JournalLog(settings.MaxLines));
        services.AddPipeline(new PipelineBuilder(typeof(Journaled<>))
            .HandlersOf(typeof(RequestHandler<,>))
            .SingleHandler()
            .EndsRun()
            .CallsRequestHandlers()
            .AfterStep<WriteJournal>());
    }

    protected override IEnumerable<string> Validate(JournalSettings settings) {
        if (settings.MaxLines is < 1 or > JournalSettings.Limit) {
            yield return $"MaxLines must be 1 to {JournalSettings.Limit}.";
        }
    }
}
