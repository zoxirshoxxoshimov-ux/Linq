public static class Classwork10
{
    public static void Run()
    {
        var productsByCategory = Data.Products
            .GroupBy(product => product.Category);

        foreach (var group in productsByCategory)
        {
            Console.WriteLine($"{group.Key}: {group.Count()} products");
        }
    }
}