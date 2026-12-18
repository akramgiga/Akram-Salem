using Pos.Inventory.Contracts;
namespace Pos.Inventory.Domain;
public sealed record StocktakeLine(Guid ProductId, Guid WarehouseId, decimal SystemQtyAtStart, decimal SoldDuringCount, decimal PurchasedDuringCount, decimal? CountedQty)
{ public decimal ExpectedQtyNow => SystemQtyAtStart - SoldDuringCount + PurchasedDuringCount; public decimal? Variance => CountedQty is null ? null : CountedQty.Value - ExpectedQtyNow; }
public sealed record InventoryReportRow(Guid ProductId, Guid WarehouseId, decimal Available, decimal WeightedAverageCost, decimal MinStockLevel, decimal ReorderPoint, decimal DaysOfCover, bool IsShortage);
public sealed class InventoryWorkflow(IStockService stock)
{
 private readonly Dictionary<Guid,List<StocktakeLine>> stocktakes=[];
 private readonly Dictionary<Guid,DateTimeOffset> openedAt=[];
 public Guid OpenStocktake(Guid warehouseId,IReadOnlyCollection<Guid> productIds) { var id=Guid.CreateVersion7(); openedAt[id]=DateTimeOffset.UtcNow; stocktakes[id]=productIds.Select(p=>new StocktakeLine(p,warehouseId,stock.Available(warehouseId,p),0,0,null)).ToList(); return id; }
 public IReadOnlyCollection<StocktakeLine> GetStocktake(Guid id) => stocktakes.TryGetValue(id,out var lines)?lines.AsReadOnly():throw new KeyNotFoundException("الجرد غير موجود");
 public StocktakeLine Count(Guid id,Guid productId,decimal countedQty) { if(countedQty<0) throw new ArgumentOutOfRangeException(nameof(countedQty)); if(!stocktakes.TryGetValue(id,out var lines) || !openedAt.TryGetValue(id,out var start)) throw new KeyNotFoundException("الجرد غير موجود"); var line=lines.Single(x=>x.ProductId==productId); var movements=stock.Movements.Where(x=>x.ProductId==productId&&x.WarehouseId==line.WarehouseId&&x.OccurredAt>=start); var updated=line with { CountedQty=countedQty, SoldDuringCount=movements.Where(x=>x.Quantity<0).Sum(x=>-x.Quantity), PurchasedDuringCount=movements.Where(x=>x.Quantity>0).Sum(x=>x.Quantity)}; lines[lines.IndexOf(line)]=updated; return updated; }
 public IReadOnlyCollection<InventoryReportRow> BuildReport(Guid? warehouseId=null) => stock.GetStockLevels(warehouseId).Select(x=>new InventoryReportRow(x.ProductId,x.WarehouseId,x.Available,stock.WeightedAverageCost(x.ProductId),x.MinStockLevel,x.ReorderPoint,x.DaysOfCover,x.Available<=x.ReorderPoint)).ToArray();
}
