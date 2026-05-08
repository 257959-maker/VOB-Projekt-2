namespace CurrencyTracker.Models;


public record CurrencyAnalysis
{
    public string BaseCurrency { get; init; } = string.Empty;
    public string TargetCurrency { get; init; } = string.Empty;
    public decimal CurrentRate { get; init; }
    public decimal HistoricalRate { get; init; }
    public decimal ChangePercentage { get; init; }
    public bool IsGrowing => ChangePercentage > 0;
}