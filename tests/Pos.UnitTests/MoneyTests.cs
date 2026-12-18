using FluentAssertions;
using Pos.SharedKernel;
using Xunit;
namespace Pos.UnitTests;
public class MoneyTests {
 [Fact] public void Uses_three_decimal_places_and_away_from_zero() => new Money(1.2345m).Round().Amount.Should().Be(1.235m);
 [Fact] public void Uses_LYD_by_default() => new Money(10m).Currency.Should().Be("LYD");
 [Fact] public void Quantity_rounds_to_four_places() => new Quantity(1.23456m).Round().Value.Should().Be(1.2346m);
}
