public static class Classwork06
{
    public static void Run()
    {
        var mostExpensiveProducts = Data.Products
            .OrderByDescending(product => product.Price)
            .Take(10);

        foreach (var product in mostExpensiveProducts)
        {
            Console.WriteLine($"{product.Name}: {product.Price}");
        }
    }
}