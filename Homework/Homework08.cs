public static class Homework08
{
    public static void Run()
    {
        var brands = Data.Products
            .Where(product => product.IsActive)
            .Select(product => product.Brand)
            .Distinct()
            .OrderBy(brand => brand);

        if (brands.Any())
        {
            Console.WriteLine(brands.Last());
        }
        else
        {
            Console.WriteLine("No active brands found.");
        }
    }
}
