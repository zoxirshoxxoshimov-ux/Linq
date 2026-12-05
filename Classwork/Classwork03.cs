public static class Classwork03
{
    public static void Run()
    {
        var technologyProducts = Data.Products
            .Where(product => product.Category == "Texnika");

        foreach (var product in technologyProducts)
        {
            Console.WriteLine(product.Name);
        }
    }
}