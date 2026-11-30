namespace Consumer.Plugins.Journal;

public sealed class JournalSettings {
    public const int Limit = 10_000;

    public int MaxLines { get; set; } = 100;
}
