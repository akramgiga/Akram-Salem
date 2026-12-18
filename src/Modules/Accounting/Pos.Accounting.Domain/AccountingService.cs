using Pos.Accounting.Contracts;
namespace Pos.Accounting.Domain;
public sealed class AccountingService : IJournalWriter
{
    private readonly List<JournalEntry> entries = [];
    public IReadOnlyCollection<JournalEntry> Entries => entries.AsReadOnly();
    public JournalEntry Post(string source, params JournalLine[] lines)
    { if (string.IsNullOrWhiteSpace(source)) throw new ArgumentException("مصدر القيد مطلوب", nameof(source)); if (lines.Length < 2 || lines.Any(x => x.Debit < 0 || x.Credit < 0 || (x.Debit > 0 && x.Credit > 0))) throw new InvalidOperationException("بنود القيد غير صالحة"); var entry = new JournalEntry(Guid.CreateVersion7(), source, DateTimeOffset.UtcNow, lines); if (!entry.IsBalanced) throw new InvalidOperationException("القيد المحاسبي غير متوازن"); entries.Add(entry); return entry; }
}
