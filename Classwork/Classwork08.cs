public static class Classwork08
{
    public static void Run()
    {
        var outOfStockProducts = Data.Products
            .Where(product => product.Stock == 0);

        foreach (var product in outOfStockProducts)
        {
            Console.WriteLine(product.Name);
        }

        Console.WriteLine($"Number out of stock: {outOfStockProducts.Count()}");
    }
}