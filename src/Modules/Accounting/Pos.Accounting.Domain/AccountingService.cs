using Pos.Accounting.Contracts;
namespace Pos.Accounting.Domain;
public sealed class AccountingService : IJournalWriter, IJournalReader
{
    private readonly List<JournalEntry> entries = [];
    public IReadOnlyCollection<JournalEntry> Entries => entries.AsReadOnly();
    public JournalEntry Post(string source, params JournalLine[] lines)
    { if (string.IsNullOrWhiteSpace(source)) throw new ArgumentException("مصدر القيد مطلوب", nameof(source)); if (lines.Length < 2 || lines.Any(x => x.Debit < 0 || x.Credit < 0 || (x.Debit > 0 && x.Credit > 0))) throw new InvalidOperationException("بنود القيد غير صالحة"); var entry = new JournalEntry(Guid.CreateVersion7(), source, DateTimeOffset.UtcNow, lines); if (!entry.IsBalanced) throw new InvalidOperationException("القيد المحاسبي غير متوازن"); entries.Add(entry); return entry; }
    public GeneralLedgerReport GetGeneralLedger(string? account = null, DateTimeOffset? from = null, DateTimeOffset? to = null)
    {
        var lines = entries.Where(x => (!from.HasValue || x.PostedAt >= from.Value) && (!to.HasValue || x.PostedAt <= to.Value))
            .OrderBy(x => x.PostedAt).ThenBy(x => x.Id)
            .SelectMany(x => x.Lines.Select(line => new { Entry = x, Line = line }))
            .Where(x => string.IsNullOrWhiteSpace(account) || x.Line.Account.Equals(account, StringComparison.OrdinalIgnoreCase))
            .GroupBy(x => x.Line.Account, StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x.Key)
            .Select(group =>
            {
                decimal running = 0;
                var reportLines = group.Select(x => { running += x.Line.Debit - x.Line.Credit; return new GeneralLedgerLine(x.Entry.Id, x.Entry.PostedAt, x.Entry.Source, x.Line.Account, x.Line.Debit, x.Line.Credit, decimal.Round(running, 3)); }).ToArray();
                var debit = decimal.Round(reportLines.Sum(x => x.Debit), 3);
                var credit = decimal.Round(reportLines.Sum(x => x.Credit), 3);
                return new GeneralLedgerAccount(group.Key, reportLines, debit, credit, decimal.Round(debit - credit, 3));
            }).ToArray();
        return new GeneralLedgerReport(lines);
    }
}
