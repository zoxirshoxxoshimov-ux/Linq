public static class Classwork01
{
    public static void Run()
    {
        var expensiveProducts = Data.Products
            .Where(product => product.Price > 1_000_000);

        foreach (var product in expensiveProducts)
        {
           Console.WriteLine($"{product.Name}: {product.Price}"); 
        }
    }

}