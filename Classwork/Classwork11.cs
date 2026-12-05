public static class Classwork11
{
    public static void Run()
    {
        var categoryAverages = Data.Products
            .GroupBy(product => product.Category)
            .Select(group => new
            {
                Category = group.Key,
                AveragePrice = group.Average(product => product.Price)
            });

        foreach (var result in categoryAverages)
        {
            Console.WriteLine($"{result.Category}: {result.AveragePrice}");
        }
    }
}