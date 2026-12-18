namespace Pos.Accounting.Contracts;
public sealed record JournalLine(string Account, decimal Debit, decimal Credit);
public sealed record JournalEntry(Guid Id, string Source, DateTimeOffset PostedAt, IReadOnlyCollection<JournalLine> Lines)
{ public bool IsBalanced => decimal.Round(Lines.Sum(x => x.Debit), 3) == decimal.Round(Lines.Sum(x => x.Credit), 3); }
public interface IJournalWriter { JournalEntry Post(string source, params JournalLine[] lines); IReadOnlyCollection<JournalEntry> Entries { get; } }
public sealed record GeneralLedgerLine(Guid JournalEntryId, DateTimeOffset PostedAt, string Source, string Account, decimal Debit, decimal Credit, decimal Balance);
public sealed record GeneralLedgerAccount(string Account, IReadOnlyCollection<GeneralLedgerLine> Lines, decimal TotalDebit, decimal TotalCredit, decimal ClosingBalance);
public sealed record GeneralLedgerReport(IReadOnlyCollection<GeneralLedgerAccount> Accounts);
public interface IJournalReader { GeneralLedgerReport GetGeneralLedger(string? account = null, DateTimeOffset? from = null, DateTimeOffset? to = null); }
