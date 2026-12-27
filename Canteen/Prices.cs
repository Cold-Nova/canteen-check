namespace Canteen;

public static class Prices
{
    public static decimal Total(decimal price, int count) => price * count;
}
