using Pos.Accounting.Contracts;
using Pos.Inventory.Contracts;
namespace Pos.Sales.Domain;
public enum PaymentMethod { Cash, BankCard, BankTransfer, MobiCash, Edfali, Credit }
public sealed record SaleLine(Guid ProductId, decimal Quantity, decimal UnitPrice);
public sealed record Payment(PaymentMethod Method, decimal Amount);
public sealed record SalesInvoice(Guid Id, IReadOnlyCollection<SaleLine> Lines, IReadOnlyCollection<Payment> Payments, decimal Total, decimal Cost, JournalEntry Journal);
public sealed class SalesService(IStockService stock, IJournalWriter journal)
{
    public SalesInvoice Post(IReadOnlyCollection<SaleLine> lines, IReadOnlyCollection<Payment> payments, DateOnly saleDate)
    { if (lines.Count == 0) throw new InvalidOperationException("الفاتورة فارغة"); if (payments.Any(x => x.Amount <= 0)) throw new InvalidOperationException("قيمة الدفع غير صالحة"); var total = decimal.Round(lines.Sum(x => x.Quantity * x.UnitPrice), 3, MidpointRounding.AwayFromZero); var paid = decimal.Round(payments.Sum(x => x.Amount), 3, MidpointRounding.AwayFromZero); if (paid != total) throw new InvalidOperationException("مجموع المدفوعات لا يساوي إجمالي الفاتورة"); decimal cost = 0; foreach (var line in lines) cost += stock.ReserveForSale(line.ProductId, line.Quantity, saleDate); var entry = journal.Post("SalesInvoice", new JournalLine("CashAndReceivables", total, 0), new JournalLine("SalesRevenue", 0, total), new JournalLine("CostOfGoodsSold", cost, 0), new JournalLine("Inventory", 0, cost)); return new SalesInvoice(Guid.CreateVersion7(), lines, payments, total, cost, entry); }
}
