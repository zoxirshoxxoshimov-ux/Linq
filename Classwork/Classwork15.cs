public static class Classwork15
{
    public static void Run()
    {
        var results = Data.Products
            .Where(product =>
                product.IsActive &&
                product.Price >= 200_000m &&
                product.Price <= 5_000_000m &&
                product.Stock > 0)
            .OrderBy(product => product.Category)
            .ThenByDescending(product => product.Price)
            .Select(product => new
            {
                product.Name,
                product.Category,
                product.Price
            });

        foreach (var product in results)
        {
            Console.WriteLine(
                $"{product.Name} | {product.Category} | {product.Price}");
        }
    }
}
