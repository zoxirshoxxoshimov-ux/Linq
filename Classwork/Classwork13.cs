public static class Classwork13
{
    public static void Run()
    {
        decimal totalStockValue = Data.Products
            .Sum(product => product.Price * product.Stock);

        Console.WriteLine($"Total stock value: {totalStockValue}");
    }
}