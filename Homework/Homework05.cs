public static class Homework05
{
    public static void Run()
    {
        var brandReports = Data.Products
            .GroupBy(product => product.Brand)
            .Select(group => new
            {
                Brand = group.Key,
                TotalStockValue = group.Sum(product => product.Price * product.Stock),
                ProductCount = group.Count()
            })
            .Where(report => report.TotalStockValue > 1_000_000)
            .OrderByDescending(report => report.TotalStockValue);

        foreach (var report in brandReports)
        {
            Console.WriteLine($"{report.Brand}: Total value={report.TotalStockValue}, " +$"Products={report.ProductCount}");
        }
    }
}