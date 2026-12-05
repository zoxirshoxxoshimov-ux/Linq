public static class Homework04
{
    public static void Run()
    {
        var brandReports = Data.Products
            .GroupBy(product => product.Brand)
            .Select(group => new
            {
                Brand = group.Key,
                ProductCount = group.Count(),
                AverageRating = group.Average(product => product.Rating),
                BestRating = group.Max(product => product.Rating)
            })
            .Where(report => report.AverageRating >= 4.5)
            .OrderByDescending(report => report.AverageRating);

        foreach (var report in brandReports)
        {
            Console.WriteLine($"{report.Brand}: Products={report.ProductCount}, " + $"Average rating={report.AverageRating:F2}, " + $"Best rating={report.BestRating}");
        }
    }
}