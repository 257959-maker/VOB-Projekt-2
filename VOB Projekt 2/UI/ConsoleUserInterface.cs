using System;
using System.Collections.Generic;
using CurrencyTracker.Abstractions;

namespace CurrencyTracker.UI;
public class ConsoleUserInterface : IUserInterface
{
    public void ShowWelcomeMessage()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("********************************************************************************");
        Console.WriteLine("* *");
        Console.WriteLine("* VÍTEJTE V POKROČILÉ APLIKACI PRO SLEDOVÁNÍ KURZŮ MĚN!                        *");
        Console.WriteLine("* *");
        Console.WriteLine("********************************************************************************");
        Console.ResetColor();
        
        Console.WriteLine("\nTato aplikace Vám pomůže zjistit aktuální kurz a porovnat jej s historickým.");
        Console.WriteLine("Data pocházejí z Evropské centrální banky.");
        Console.WriteLine("\nStiskněte libovolnou klávesu pro pokračování do hlavní nabídky...");
        Console.ReadKey();
    }

    public void ShowHeader()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== HLAVNÍ NABÍDKA: SLEDOVÁNÍ KURZŮ ===");
        Console.ResetColor();
        Console.WriteLine("--------------------------------------------------------------------------------");
    }

    public void ShowAvailableCurrencies(Dictionary<string, string> currencies)
    {
        Console.WriteLine("Zde je nabídka podporovaných měn, ze které si můžete vybrat:\n");
        
        int counter = 0;
        foreach (var currency in currencies)
        {
            Console.Write($"{currency.Key} ({currency.Value.Split(' ')[0]}) \t| ");
            counter++;
            if (counter % 4 == 0) Console.WriteLine();
        }
        Console.WriteLine("\n--------------------------------------------------------------------------------");
    }

    public string GetUserInput(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public int GetHistoricalTimeframeChoice()
    {
        Console.WriteLine("\nVyberte, jak daleko do historie chcete kurz porovnat:");
        Console.WriteLine("1) 1 týden (7 dní)");
        Console.WriteLine("2) 1 měsíc (30 dní)");
        Console.WriteLine("3) 1 rok (365 dní)");
        Console.WriteLine("4) 5 let (1825 dní)");
        
        while (true)
        {
            Console.Write("Vaše volba (1-4): ");
            var volba = Console.ReadLine()?.Trim();
            
            switch (volba)
            {
                case "1": return 7;
                case "2": return 30;
                case "3": return 365;
                case "4": return 1825;
                default:
                    ShowError("Neplatná volba. Prosím, zadejte číslo 1, 2, 3 nebo 4.", isWarningOnly: true);
                    break;
            }
        }
    }

    public void ShowResults(string baseCurr, string targetCurr, decimal current, decimal historical, decimal change, bool isGrowing, int daysBack)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nAktuální kurz:        1 {baseCurr} = {current} {targetCurr}");
        Console.WriteLine($"Kurz před {daysBack} dny:     1 {baseCurr} = {historical} {targetCurr}");
        
        string trendSymbol = isGrowing ? "ROSTE 📈" : "KLESÁ 📉";
        Console.WriteLine($"Vývoj kurzu:          {trendSymbol} ({change:F2} %)");
        Console.ResetColor();
    }

    public void ShowError(string message, bool isWarningOnly = false)
    {
        Console.ForegroundColor = isWarningOnly ? ConsoleColor.Yellow : ConsoleColor.Red;
        Console.WriteLine(isWarningOnly ? $"\n[Chyba vstupu]: {message}" : $"\n[Chyba aplikace]: {message}");
        Console.ResetColor();
    }

    public bool AskToCompareAnotherTarget(string baseCurrency)
    {
        Console.WriteLine("\n--------------------------------------------------------------------------------");
        Console.Write($"Chcete k výchozí měně {baseCurrency} přirovnat další cílovou měnu? (A/N): ");
        var volba = Console.ReadLine()?.Trim().ToUpper() ?? "N";
        return volba == "A" || volba == "ANO";
    }

    public bool AskToContinue()
    {
        Console.WriteLine("--------------------------------------------------------------------------------");
        Console.Write("Chcete začít úplně znovu (jiná výchozí měna / jiný čas)? (A/N): ");
        var volba = Console.ReadLine()?.Trim().ToUpper() ?? "N";
        return volba == "A" || volba == "ANO";
    }
}