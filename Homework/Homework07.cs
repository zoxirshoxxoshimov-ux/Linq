public static class Homework07
{
    public static void Run()
    {
        var topInvestments = Data.Products
            .Where(product => product.IsActive)
            .Select(product => new
            {
                product.Name,
                product.Category,
                InvestmentScore =
                    product.Price * product.Stock * (decimal)product.Rating
            })
            .Where(result => result.InvestmentScore >= 1_000_000)
            .OrderByDescending(result => result.InvestmentScore)
            .Take(10);

        foreach (var result in topInvestments)
        {
            Console.WriteLine($"{result.Name} | {result.Category} | Score: {result.InvestmentScore}");
        }
    }
}