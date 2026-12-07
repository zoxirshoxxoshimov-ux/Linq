public static class Homework09
{
    public static void Run()
    {
        var categoryReports = Data.Products
            .GroupBy(product => product.Category)
            .Select(group => new
            {
                Category = group.Key,
                ProductCount = group.Count(),
                ActiveCount = group.Count(product => product.IsActive),
                AverageRating = group.Average(product => product.Rating),
                TotalStockValue = group.Sum(
                    product => product.Price * product.Stock),
                LowestPrice = group.Min(product => product.Price),
                HighestPrice = group.Max(product => product.Price)
            })
            .Where(report => report.ProductCount >= 3)
            .OrderByDescending(report => report.ActiveCount)
            .ThenByDescending(report => report.AverageRating);

        foreach (var report in categoryReports)
        {
            Console.WriteLine($"{report.Category}: Count={report.ProductCount}, " + $"Active={report.ActiveCount}, " + $"Average rating={report.AverageRating}, " + $"Stock value={report.TotalStockValue}, " +$"Lowest={report.LowestPrice}, Highest={report.HighestPrice}");
        }
    }
}
