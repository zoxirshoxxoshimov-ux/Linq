public static class Homework02
{
    public static void Run()
    {
        var matchingProducts = Data.Products
            .Where(product =>
                (product.Category == "Telefonlar" ||
                 product.Category == "Texnika") &&
                product.IsActive &&
                (product.Brand == "Samsung" ||
                 product.Brand == "Sony"))
            .OrderByDescending(product => product.Price)
            .Select(product => new
            {
                product.Name,
                product.Brand,
                product.Price
            });

        foreach (var product in matchingProducts)
        {
            Console.WriteLine($"{product.Name} | {product.Brand} | {product.Price}");
        }
    }
}