using Pos.Accounting.Contracts;
using Pos.Inventory.Contracts;

namespace Pos.Accounting.Domain;

/// <summary>Converts stock movements into balanced inventory journal entries.</summary>
public sealed class InventoryAccountingBridge(IJournalWriter journal) : IStockMovementPublisher
{
    public void Publish(StockMoved movement)
    {
        var value = decimal.Round(Math.Abs(movement.Quantity) * movement.UnitCost, 3, MidpointRounding.AwayFromZero);
        if (value == 0) return;

        // Sales are posted atomically by SalesService with revenue, receivables and COGS.
        if (movement.Reason.Equals("Sale", StringComparison.OrdinalIgnoreCase)) return;

        if (movement.Quantity > 0 && movement.Reason.Equals("Purchase", StringComparison.OrdinalIgnoreCase))
        {
            journal.Post("InventoryPurchase", new JournalLine("Inventory", value, 0), new JournalLine("AccountsPayable", 0, value));
            return;
        }

        if (movement.Reason.Equals("PurchaseReturn", StringComparison.OrdinalIgnoreCase) && movement.Quantity < 0)
        {
            journal.Post("PurchaseReturn", new JournalLine("AccountsPayable", value, 0), new JournalLine("Inventory", 0, value));
            return;
        }

        if (movement.Reason.Equals("SalesReturn", StringComparison.OrdinalIgnoreCase) && movement.Quantity > 0)
        {
            journal.Post("SalesReturn", new JournalLine("Inventory", value, 0), new JournalLine("CostOfGoodsSold", 0, value));
            return;
        }

        if (movement.Quantity < 0)
            journal.Post("InventoryAdjustment", new JournalLine("InventoryAdjustmentExpense", value, 0), new JournalLine("Inventory", 0, value));
    }
}

public enum AccountClass { Asset, Liability, Equity, Revenue, Expense, Zakat }
public sealed record Account(string Code, string Name, AccountClass Class, bool IsActive = true);

public static class StandardAccounts
{
    public static IReadOnlyCollection<Account> All { get; } =
    [
        new("1100", "المخزون", AccountClass.Asset),
        new("2100", "الموردون", AccountClass.Liability),
        new("4100", "إيرادات المبيعات", AccountClass.Revenue),
        new("5100", "تكلفة البضاعة المباعة", AccountClass.Expense),
        new("5200", "مصروف تسوية المخزون", AccountClass.Expense),
        new("5300", "مخصص الزكاة", AccountClass.Zakat)
    ];
}
