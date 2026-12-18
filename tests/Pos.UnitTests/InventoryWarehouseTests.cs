using FluentAssertions;
using Pos.Inventory.Contracts;
using Pos.Inventory.Domain;
using Xunit;
namespace Pos.UnitTests;
public class InventoryWarehouseTests {
 [Fact] public void Stock_isolated_between_warehouses() { var s=new InventoryService(); var p=Guid.CreateVersion7(); var w1=Guid.CreateVersion7(); var w2=Guid.CreateVersion7(); s.AddWarehouse(w1,"TRP","طرابلس"); s.AddWarehouse(w2,"BEN","بنغازي"); s.AddProduct(p,"A","ماء",false,false,PickingStrategy.Fifo); s.Receive(w1,p,10,1); s.Receive(w2,p,3,1); s.Available(w1,p).Should().Be(10); s.Available(w2,p).Should().Be(3); s.Available(p).Should().Be(13); }
 [Fact] public void Below_min_and_near_reorder_alerts_are_generated() { var s=new InventoryService(); var p1=Guid.CreateVersion7(); var p2=Guid.CreateVersion7(); var w=Guid.CreateVersion7(); s.AddWarehouse(w,"TRP","طرابلس"); s.AddProduct(p1,"A","صنف أ",false,false,PickingStrategy.Fifo,5,20,8); s.AddProduct(p2,"B","صنف ب",false,false,PickingStrategy.Fifo,2,20,4); s.Receive(w,p1,3,1); s.Receive(w,p2,4,1); var alerts=s.GetShortageAlerts(w); alerts.Single(x=>x.ProductId==p1).Kind.Should().Be(StockAlertKind.BelowMin); alerts.Single(x=>x.ProductId==p2).Kind.Should().Be(StockAlertKind.NearReorder); }
 [Fact] public void Zero_stock_is_out_of_stock_with_reorder_suggestion() { var s=new InventoryService(); var p=Guid.CreateVersion7(); s.AddProduct(p,"A","صنف",false,false,PickingStrategy.Fifo,2,10,4); s.GetShortageAlerts().Single(x=>x.ProductId==p).Kind.Should().Be(StockAlertKind.OutOfStock); s.GetShortageAlerts().Single().SuggestedReorderQuantity.Should().Be(10); }
}
