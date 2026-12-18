using Pos.SharedKernel;
namespace Pos.Inventory.Contracts;
public enum PickingStrategy { Fifo, Fefo }
public sealed record StockMoved(Guid ProductId, decimal Quantity, decimal UnitCost, string Reason, DateTimeOffset OccurredAt);
public interface IStockService
{
    void AddProduct(Guid productId, string code, string name, bool trackExpiry, bool blockExpiredSale, PickingStrategy strategy);
    void Receive(Guid productId, decimal quantity, decimal unitCost, DateOnly? expiryDate = null);
    decimal Available(Guid productId);
    decimal WeightedAverageCost(Guid productId);
    decimal ReserveForSale(Guid productId, decimal quantity, DateOnly saleDate);
    IReadOnlyCollection<StockMoved> Movements { get; }
}
