namespace Pos.Inventory.Contracts;
public enum PickingStrategy { Fifo, Fefo }
public enum StockAlertKind { OutOfStock, BelowMin, NearReorder }
public sealed record Warehouse(Guid Id, string Code, string Name, bool IsActive = true);
public sealed record Product(Guid Id, string Code, string Name, bool TrackExpiry, bool BlockExpiredSale, PickingStrategy PickingStrategy, decimal MinStockLevel = 0, decimal MaxStockLevel = 0, decimal ReorderPoint = 0);
public sealed record StockMoved(Guid ProductId, Guid WarehouseId, decimal Quantity, decimal UnitCost, string Reason, DateTimeOffset OccurredAt);
public interface IStockMovementPublisher { void Publish(StockMoved movement); }
public sealed record StockLevel(Guid ProductId, Guid WarehouseId, decimal Available, decimal MinStockLevel, decimal ReorderPoint, decimal DailyVelocity, decimal DaysOfCover);
public sealed record StockShortageAlert(Guid ProductId, Guid WarehouseId, StockAlertKind Kind, decimal Available, decimal Threshold, decimal SuggestedReorderQuantity);
public interface IStockService
{
    void AddWarehouse(Guid warehouseId, string code, string name);
    void AddProduct(Guid productId, string code, string name, bool trackExpiry, bool blockExpiredSale, PickingStrategy strategy, decimal minStockLevel = 0, decimal maxStockLevel = 0, decimal reorderPoint = 0);
    void Receive(Guid productId, decimal quantity, decimal unitCost, DateOnly? expiryDate = null);
    void Receive(Guid warehouseId, Guid productId, decimal quantity, decimal unitCost, DateOnly? expiryDate = null);
    decimal Available(Guid productId);
    decimal Available(Guid warehouseId, Guid productId);
    decimal WeightedAverageCost(Guid productId);
    decimal ReserveForSale(Guid productId, decimal quantity, DateOnly saleDate);
    decimal ReserveForSale(Guid warehouseId, Guid productId, decimal quantity, DateOnly saleDate);
    IReadOnlyCollection<StockLevel> GetStockLevels(Guid? warehouseId = null);
    IReadOnlyCollection<StockShortageAlert> GetShortageAlerts(Guid? warehouseId = null);
    IReadOnlyCollection<Warehouse> Warehouses { get; }
    IReadOnlyCollection<StockMoved> Movements { get; }
}
