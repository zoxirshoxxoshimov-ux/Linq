public static class Classwork02
{
    public static void Run()
    {
        var active = Data.Products
            .Where(activeProuct => activeProuct.IsActive);

        foreach(var activeProduct in active)
        {
            Console.WriteLine($"{activeProduct.Name}: {activeProduct.Price}"); 
        }
    }
}