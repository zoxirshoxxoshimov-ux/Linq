public static class Homework10
{
    public static void Run()
    {
        var categoryReports = Data.Products
            .Where(product =>
                product.IsActive &&
                product.Stock > 0 &&
                product.Price >= 150_000m &&
                product.Price <= 8_000_000m)
            .GroupBy(product => product.Category)
            .Select(group => new
            {
                Category = group.Key,
                ProductCount = group.Count(),
                AveragePrice = group.Average(product => product.Price),
                AverageRating = group.Average(product => product.Rating),
                CheapestName = group.MinBy(product => product.Price)!.Name,
                HighestRatedName = group.MaxBy(product => product.Rating)!.Name,
                TotalStockValue = group.Sum(
                    product => product.Price * product.Stock)
            })
            .Where(report => report.AverageRating >= 4.5)
            .OrderByDescending(report => report.AveragePrice)
            .Take(5);

        foreach (var report in categoryReports)
        {
            Console.WriteLine($"{report.Category}: Count={report.ProductCount}, " + $"Average price={report.AveragePrice}, " + $"Average rating={report.AverageRating}, " + $"Cheapest={report.CheapestName}, " + $"Highest rated={report.HighestRatedName}, " + $"Stock value={report.TotalStockValue}");
        }
    }
}
