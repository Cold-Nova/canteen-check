namespace Canteen;

public static class Prices
{
    public static decimal Total(decimal price, int count) => price * count;
    public static int Delivery(int total) => total >= 100 ? 0 : 10;
}
