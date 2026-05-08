using System.Collections.Generic;

namespace CurrencyTracker.Abstractions;


public interface IUserInterface
{
    void ShowWelcomeMessage();
    void ShowHeader();
    void ShowAvailableCurrencies(Dictionary<string, string> currencies);
    string GetUserInput(string prompt);
    
    int GetHistoricalTimeframeChoice(); 
    
    void ShowResults(string baseCurr, string targetCurr, decimal current, decimal historical, decimal change, bool isGrowing, int daysBack);
    
    void ShowError(string message, bool isWarningOnly = false);
    
    bool AskToCompareAnotherTarget(string baseCurrency); 
    bool AskToContinue();
}