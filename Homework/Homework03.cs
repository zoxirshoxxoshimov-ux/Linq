public static class Homework03
{
    public static void Run()
    {
        var topProductsByCategory = Data.Products
            .GroupBy(product => product.Category)
            .SelectMany(group => group
                .OrderByDescending(product => product.Price)
                .Take(2))
            .OrderBy(product => product.Category)
            .ThenByDescending(product => product.Price)
            .Select(product => new
            {
                product.Category,
                product.Name,
                product.Price
            });

        foreach (var product in topProductsByCategory)
        {
            Console.WriteLine($"{product.Category} | {product.Name} | {product.Price}");
        }
    }
}