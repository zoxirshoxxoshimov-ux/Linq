public static class Homework01
{
    public static void Run()
    {
        var lowStockProducts = Data.Products
            .Where(product =>
                product.IsActive &&
                product.Stock <= 5 &&
                product.Stock != 0)
            .OrderBy(product => product.Stock);

        foreach (var product in lowStockProducts)
        {
            Console.WriteLine($"{product.Name}: Stock={product.Stock}, Rating={product.Rating}");
        }
    }
}