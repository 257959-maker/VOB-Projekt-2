using CurrencyTracker.Models;

namespace CurrencyTracker.Abstractions;


public interface ICurrencyProvider
{
    Task<IEnumerable<CurrencyRate>> GetLatestRatesAsync(string baseCurrency);
    Task<IEnumerable<CurrencyRate>> GetHistoricalRatesAsync(string baseCurrency, DateTime date);
    Task<Dictionary<string, string>> GetAvailableCurrenciesAsync();
}