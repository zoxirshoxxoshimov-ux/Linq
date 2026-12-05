public static class Classwork07
{
    public static void Run()
    {
        var highlyRatedProducts = Data.Products
            .Where(product => product.Rating >= 4.5)
            .OrderByDescending(product => product.Rating);

        foreach (var product in highlyRatedProducts)
        {
            Console.WriteLine($"{product.Name}: {product.Rating}");
        }
    }
}