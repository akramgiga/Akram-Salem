namespace Pos.Accounting.Contracts;
public sealed record JournalLine(string Account, decimal Debit, decimal Credit);
public sealed record JournalEntry(Guid Id, string Source, DateTimeOffset PostedAt, IReadOnlyCollection<JournalLine> Lines)
{ public bool IsBalanced => decimal.Round(Lines.Sum(x => x.Debit), 3) == decimal.Round(Lines.Sum(x => x.Credit), 3); }
public interface IJournalWriter { JournalEntry Post(string source, params JournalLine[] lines); IReadOnlyCollection<JournalEntry> Entries { get; } }
