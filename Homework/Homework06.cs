public static class Homework06
{
    public static void Run()
    {
        int pageSize = 10;
        int pageNumber = 2;

        var page = Data.Products
            .OrderBy(product => product.Brand)
            .ThenBy(product => product.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(product => new
            {
                product.Brand,
                product.Name
            });

        foreach (var product in page)
        {
            Console.WriteLine($"{product.Brand}: {product.Name}");
        }
    }
}