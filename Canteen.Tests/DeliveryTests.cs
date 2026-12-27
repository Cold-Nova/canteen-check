using Canteen;
using Xunit;

public class DeliveryTests
{
    [Theory]
    [InlineData(99, 10)]
    [InlineData(100, 0)]
    [InlineData(250, 0)]
    public void Delivery_is_free_from_100(int total, int cost) => Assert.Equal(cost, Prices.Delivery(total));
}
