namespace CurrencyTracker.UI;


public static class InputValidator
{
    public static void ValidateCurrency(string input, Dictionary<string, string> validCurrencies)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            throw new ArgumentException("Kód měny nesmí být prázdný.");
        }

        if (input.Length != 3)
        {
            throw new ArgumentException($"Kód měny '{input}' musí mít přesně 3 písmena, např USD nebo EUR viz tabulka.");
        }

        if (!input.All(char.IsLetter))
        {
            throw new ArgumentException($"Kód měny '{input}' může obsahovat pouze písmena. Čísla ani speciální znaky nejsou povoleny.");
        }

        if (!validCurrencies.ContainsKey(input))
        {
            throw new ArgumentException($"Kód měny '{input}' se nenachází v seznamu podporovaných světových měn, prosím zvolte jednu z uvedených v tabulce.");
        }
    }
}