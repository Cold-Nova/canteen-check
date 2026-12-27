using Canteen;
using Xunit;

public class PricesTests
{
    [Fact]
    public void Three_waakye_cost_66() => Assert.Equal(66m, Prices.Total(22m, 3));
}
