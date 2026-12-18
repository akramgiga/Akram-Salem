using Pos.Inventory.Contracts;
namespace Pos.Inventory.Domain;
public sealed record Product(Guid Id, string Code, string Name, bool TrackExpiry, bool BlockExpiredSale, PickingStrategy PickingStrategy);
public sealed class InventoryService : IStockService
{
    private sealed class Batch(decimal quantity, decimal cost, DateOnly? expiry, DateTimeOffset received)
    { public decimal Quantity { get; set; } = quantity; public decimal Cost { get; } = cost; public DateOnly? Expiry { get; } = expiry; public DateTimeOffset Received { get; } = received; }
    private readonly Dictionary<Guid, Product> products = new();
    private readonly Dictionary<Guid, List<Batch>> batches = new();
    private readonly List<StockMoved> movements = new();
    private readonly object gate = new();
    public IReadOnlyCollection<StockMoved> Movements => movements.AsReadOnly();
    public void AddProduct(Guid id, string code, string name, bool trackExpiry, bool blockExpiredSale, PickingStrategy strategy)
    { lock (gate) { if (products.ContainsKey(id)) throw new InvalidOperationException("المنتج موجود مسبقاً"); products[id] = new Product(id, code, name, trackExpiry, blockExpiredSale, strategy); batches[id] = []; } }
    public void Receive(Guid id, decimal quantity, decimal unitCost, DateOnly? expiryDate = null)
    { if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity)); if (unitCost < 0) throw new ArgumentOutOfRangeException(nameof(unitCost)); lock (gate) { EnsureProduct(id); batches[id].Add(new Batch(quantity, unitCost, expiryDate, DateTimeOffset.UtcNow)); movements.Add(new StockMoved(id, quantity, unitCost, "Purchase", DateTimeOffset.UtcNow)); } }
    public decimal Available(Guid id) { lock (gate) { EnsureProduct(id); return batches[id].Sum(x => x.Quantity); } }
    public decimal WeightedAverageCost(Guid id) { lock (gate) { EnsureProduct(id); var live = batches[id].Where(x => x.Quantity > 0).ToList(); var qty = live.Sum(x => x.Quantity); return qty <= 0 ? 0 : decimal.Round(live.Sum(x => x.Quantity * x.Cost) / qty, 4, MidpointRounding.AwayFromZero); } }
    public decimal ReserveForSale(Guid id, decimal quantity, DateOnly saleDate)
    { if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity)); lock (gate) { EnsureProduct(id); var product = products[id]; if (Available(id) < quantity) throw new InvalidOperationException("الكمية المتاحة لا تكفي للبيع"); var candidates = batches[id].Where(x => x.Quantity > 0 && (!product.BlockExpiredSale || !x.Expiry.HasValue || x.Expiry.Value >= saleDate)).OrderBy(x => product.PickingStrategy == PickingStrategy.Fefo ? (x.Expiry ?? DateOnly.MaxValue) : DateOnly.FromDateTime(x.Received.UtcDateTime)).ThenBy(x => x.Received).ToList(); if (candidates.Sum(x => x.Quantity) < quantity) throw new InvalidOperationException("لا يمكن بيع كمية منتهية الصلاحية"); var remaining = quantity; decimal cost = 0; foreach (var batch in candidates) { var taken = Math.Min(remaining, batch.Quantity); batch.Quantity -= taken; remaining -= taken; cost += taken * batch.Cost; if (remaining == 0) break; } var average = decimal.Round(cost / quantity, 4, MidpointRounding.AwayFromZero); movements.Add(new StockMoved(id, -quantity, average, "Sale", DateTimeOffset.UtcNow)); return average; } }
    private void EnsureProduct(Guid id) { if (!products.ContainsKey(id)) throw new KeyNotFoundException("المنتج غير موجود"); }
}
