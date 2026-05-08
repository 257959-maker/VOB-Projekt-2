using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using CurrencyTracker.Abstractions;
using CurrencyTracker.Infrastructure;
using CurrencyTracker.Services;
using CurrencyTracker.UI;

using var client = new HttpClient();
var provider = new FrankfurterProvider(client);
var service = new CurrencyService(provider);
IUserInterface ui = new ConsoleUserInterface();

Console.WriteLine("Probíhá inicializace aplikace a stahování dat o měnách...");
Dictionary<string, string> availableCurrencies;

try
{
    availableCurrencies = await provider.GetAvailableCurrenciesAsync();
}
catch (Exception ex)
{
    ui.ShowError($"Chyba při startu aplikace: {ex.Message}");
    return; 
}


ui.ShowWelcomeMessage();

bool keepRunningTotal = true;


while (keepRunningTotal)
{
    ui.ShowHeader();
    ui.ShowAvailableCurrencies(availableCurrencies);

    string baseMena = string.Empty;
    int daysBack = 7;

    try
    {
    
        baseMena = ui.GetUserInput("\nZadejte zkratku výchozí měny (např. EUR): ").ToUpper();
        InputValidator.ValidateCurrency(baseMena, availableCurrencies);

      
        daysBack = ui.GetHistoricalTimeframeChoice();
    }
    catch (ArgumentException ex)
    {
        ui.ShowError(ex.Message, isWarningOnly: true);
        ui.AskToContinue(); 
        continue;          
    }

    bool keepComparingTargets = true;

    while (keepComparingTargets)
    {
        try
        {
            Console.WriteLine($"\n--- Aktivní nastavení -> Výchozí měna: {baseMena} | Historie: {daysBack} dní ---");
            var targetMena = ui.GetUserInput("Zadejte zkratku CÍLOVÉ měny (např. CZK, USD, GBP): ").ToUpper();
            InputValidator.ValidateCurrency(targetMena, availableCurrencies);

            Console.WriteLine("\nStahuji a analyzuji data ze sítě...");
            var analysis = await service.GetTrendAsync(baseMena, targetMena, daysBack);

            ui.ShowResults(
                analysis.BaseCurrency, 
                analysis.TargetCurrency, 
                analysis.CurrentRate, 
                analysis.HistoricalRate, 
                analysis.ChangePercentage, 
                analysis.IsGrowing,
                daysBack
            );
        }
        catch (ArgumentException ex) 
        {
            ui.ShowError(ex.Message, isWarningOnly: true);
        }
        catch (Exception ex) 
        {
            ui.ShowError(ex.Message, isWarningOnly: false);
        }

        keepComparingTargets = ui.AskToCompareAnotherTarget(baseMena);
    }

    keepRunningTotal = ui.AskToContinue();
}

Console.Clear();
Console.WriteLine("Děkuji za použití aplikace. Nashledanou!");