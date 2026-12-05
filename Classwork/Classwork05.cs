public static class Classwork05
{
    public static void Run()
    {
        var cheapestProducts = Data.Products
            .OrderBy(product => product.Price)
            .Take(5);

        foreach (var product in cheapestProducts)
        {
            Console.WriteLine($"{product.Name}: {product.Price}");
        }
    }
}