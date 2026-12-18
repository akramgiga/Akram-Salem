using FluentAssertions;
using Pos.Accounting.Contracts;
using Pos.Accounting.Domain;
using Pos.Inventory.Contracts;
using Pos.Inventory.Domain;
using Pos.Sales.Domain;
using Xunit;
namespace Pos.UnitTests;
public class PosDomainTests {
 [Fact] public void WAC_uses_weighted_cost() { var inv=new InventoryService(); var id=Guid.CreateVersion7(); inv.AddProduct(id,"A","سكر",false,false,PickingStrategy.Fifo); inv.Receive(id,10,2); inv.Receive(id,10,4); inv.WeightedAverageCost(id).Should().Be(3); }
 [Fact] public void FEFO_blocks_expired_batch_and_sells_valid_batch() { var inv=new InventoryService(); var id=Guid.CreateVersion7(); inv.AddProduct(id,"B","حليب",true,true,PickingStrategy.Fefo); inv.Receive(id,2,1,DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1))); inv.Receive(id,2,2,DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5))); inv.Invoking(x=>x.ReserveForSale(id,3,DateOnly.FromDateTime(DateTime.UtcNow))).Should().Throw<InvalidOperationException>(); inv.ReserveForSale(id,2,DateOnly.FromDateTime(DateTime.UtcNow)).Should().Be(2); }
 [Fact] public void Split_payments_must_reconcile_and_journal_is_balanced() { var inv=new InventoryService(); var id=Guid.CreateVersion7(); inv.AddProduct(id,"C","قهوة",false,false,PickingStrategy.Fifo); inv.Receive(id,5,1); var accounting=new AccountingService(); var sales=new SalesService(inv,accounting); var sale=sales.Post([new SaleLine(id,2,3.333m)],[new Payment(PaymentMethod.Cash,3m),new Payment(PaymentMethod.MobiCash,3.666m)],DateOnly.FromDateTime(DateTime.UtcNow)); sale.Total.Should().Be(6.666m); sale.Journal.IsBalanced.Should().BeTrue(); }
}
