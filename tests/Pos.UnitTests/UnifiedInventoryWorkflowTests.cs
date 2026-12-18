using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Pos.Identity.Infrastructure;
using Pos.Inventory.Contracts;
using Pos.Inventory.Domain;
using Xunit;
namespace Pos.UnitTests;
public class UnifiedInventoryWorkflowTests {
 [Fact] public void Item_entry_to_stocktake_and_report_preserves_expected_quantity_formula() { var stock=new InventoryService(); var warehouse=Guid.CreateVersion7(); var product=Guid.CreateVersion7(); stock.AddWarehouse(warehouse,"TRP","طرابلس"); stock.AddProduct(product,"ITEM-1","صنف 1",false,false,PickingStrategy.Fifo,2,10,4); stock.Receive(warehouse,product,10,2); var workflow=new InventoryWorkflow(stock); var stocktake=workflow.OpenStocktake(warehouse,[product]); stock.ReserveForSale(warehouse,product,3,DateOnly.FromDateTime(DateTime.UtcNow)); var line=workflow.Count(stocktake,product,8); line.SystemQtyAtStart.Should().Be(10); line.ExpectedQtyNow.Should().Be(7); line.Variance.Should().Be(1); workflow.BuildReport(warehouse).Single().Available.Should().Be(7); }
 [Fact] public void Unified_context_contains_identity_inventory_sales_accounting_and_stocktake_models() { var options=new DbContextOptionsBuilder<PosDbContext>().UseSqlServer("Server=unused;Database=unused").Options; using var db=new PosDbContext(options); db.Model.FindEntityType(typeof(User)).Should().NotBeNull(); db.Model.FindEntityType(typeof(CatalogProductRecord)).Should().NotBeNull(); db.Model.FindEntityType(typeof(InventoryBatchRecord)).Should().NotBeNull(); db.Model.FindEntityType(typeof(SalesInvoiceRecord)).Should().NotBeNull(); db.Model.FindEntityType(typeof(StocktakeRecord)).Should().NotBeNull(); db.Model.FindEntityType(typeof(JournalEntryRecord)).Should().NotBeNull(); }
}
