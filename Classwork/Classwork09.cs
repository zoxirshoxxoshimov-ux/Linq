public static class Classwork09
{
    public static void Run()
    {
        var categories = Data.Products
            .Select(product => product.Category)
            .Distinct();

        foreach (var category in categories)
        {
            Console.WriteLine(category);
        }
    }
}