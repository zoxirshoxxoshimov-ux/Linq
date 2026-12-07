public static class Classwork14
{
    public static void Run()
    {
        var topBrands = Data.Products
            .GroupBy(product => product.Brand)
            .Select(group => new
            {
                Brand = group.Key,
                ProductCount = group.Count()
            })
            .OrderByDescending(brand => brand.ProductCount)
            .Take(3);

        foreach (var brand in topBrands)
        {
            Console.WriteLine($"{brand.Brand}: {brand.ProductCount} products");
        }
    }
}
