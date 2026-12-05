public static class Classwork04
{
    public static void Run()
    {
        var samsungProducts = Data.Products
            .Where(product => product.Brand == "Samsung");

        if (samsungProducts.Any())
        {
            foreach (var product in samsungProducts)
            {
                Console.WriteLine(product.Name);
            }
        }
        else
        {
            Console.WriteLine("No Samsung products found.");
        }
    }
}