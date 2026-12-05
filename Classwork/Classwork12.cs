public static class Classwork12
{
    public static void Run()
    {
        var productsById = Data.Products
            .ToDictionary(product => product.Id);

        var product = productsById[25];
        Console.WriteLine($"{product.Name}: {product.Price}");
    }
}