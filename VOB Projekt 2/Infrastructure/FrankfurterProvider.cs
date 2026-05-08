using System.Net.Http.Json;
using CurrencyTracker.Abstractions;
using CurrencyTracker.Models;

namespace CurrencyTracker.Infrastructure;

public class FrankfurterProvider : ICurrencyProvider
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://api.frankfurter.app";

    public FrankfurterProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Dictionary<string, string>> GetAvailableCurrenciesAsync()
    {
        try
        {
            var currencies = await _httpClient.GetFromJsonAsync<Dictionary<string, string>>($"{BaseUrl}/currencies");
            return currencies ?? new Dictionary<string, string>();
        }
        catch (HttpRequestException ex)
        {
            throw new Exception("Nepodařilo se připojit k API pro načtení seznamu měn. Zkontrolujte připojení k internetu.", ex);
        }
    }

    public async Task<IEnumerable<CurrencyRate>> GetLatestRatesAsync(string baseCurrency)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<FrankfurterDto>($"{BaseUrl}/latest?from={baseCurrency}");
            return MapToDomain(response);
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Chyba při stahování aktuálního kurzu pro měnu {baseCurrency}.", ex);
        }
    }

    public async Task<IEnumerable<CurrencyRate>> GetHistoricalRatesAsync(string baseCurrency, DateTime date)
    {
        try
        {
            var dateStr = date.ToString("yyyy-MM-dd");
            var response = await _httpClient.GetFromJsonAsync<FrankfurterDto>($"{BaseUrl}/{dateStr}?from={baseCurrency}");
            return MapToDomain(response);
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Chyba při stahování historického kurzu z data {date:dd.MM.yyyy}.", ex);
        }
    }

    private IEnumerable<CurrencyRate> MapToDomain(FrankfurterDto? dto) =>
        dto?.Rates?.Select(kvp => new CurrencyRate(kvp.Key, kvp.Value)) 
        ?? Enumerable.Empty<CurrencyRate>();
}