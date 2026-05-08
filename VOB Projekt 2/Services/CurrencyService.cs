using CurrencyTracker.Abstractions;
using CurrencyTracker.Models;

namespace CurrencyTracker.Services;

public class CurrencyService
{
    private readonly ICurrencyProvider _provider;

    public CurrencyService(ICurrencyProvider provider)
    {
        _provider = provider;
    }

    public async Task<CurrencyAnalysis> GetTrendAsync(string baseCurr, string targetCurr, int daysBack)
    {
        if (baseCurr == targetCurr)
            throw new InvalidOperationException("Výchozí a cílová měna musí být různé.");

        var latestTask = _provider.GetLatestRatesAsync(baseCurr);
        var historicalTask = _provider.GetHistoricalRatesAsync(baseCurr, DateTime.Now.AddDays(-daysBack));

        await Task.WhenAll(latestTask, historicalTask);

        var current = latestTask.Result.FirstOrDefault(r => r.Code == targetCurr);
        var old = historicalTask.Result.FirstOrDefault(r => r.Code == targetCurr);

        if (current == null || old == null)
            throw new KeyNotFoundException($"Data pro cílovou měnu '{targetCurr}' nebyla v API nalezena.");

        return new CurrencyAnalysis
        {
            BaseCurrency = baseCurr,
            TargetCurrency = targetCurr,
            CurrentRate = current.Rate,
            HistoricalRate = old.Rate,
            ChangePercentage = ((current.Rate - old.Rate) / old.Rate) * 100
        };
    }
}