# VOB-Projekt-2  Kurzy měn
Konzolová aplikace stahuje aktuální a historické kurzy měn z veřejného API (Frankfurter) a dál je zpracovává.

Architektura: Rozdělil jsem projekt do několika vrstev: Model - CurrencyRate.cs a CurrencyAnalysis.cs: Mapují data a reprezentují výsledky analýzy. Infrastructure - FrankfurterProvider.cs a FrankfurterDto.cs: Stahují data z API. Interface - ICurrencyProvider.cs a IUserInterface.cs: Rozhraní umožňují snadnou výměnu poskytovatele dat nebo klientského prostředí. Services - CurrencyService.cs: Oddělená logika pro výpočet kurzových trendů a procentuálních změn. UI - ConsoleUserInterface.cs a InputValidator.cs: Starají se čistě o komunikaci s uživatelem, výpisy do konzole a validaci vstupů.

Asynchronní zpracování: Používám HttpClient a async/await. Stažení neblokuje hlavní vlákno a odpověď se rovnou asynchronně parsuje. Pro maximální optimalizaci se požadavky na aktuální a historická data spouštějí paralelně pomocí Task.WhenAll.

Zpracování dat: Pomocí LINQ dělám s daty v C# další operace: Mapování: Převádí stažená surová data z API na doménové objekty. Analýza : Porovnává aktuální kurz s historickým kurzem a určuje procentuální rozdíl a směr vývoje růst či pokles.

Výjimky a chybové stavy: Stažení dat i validace uživatelských vstupů jsou chráněny try-catch bloky. Pokud zadá uživatel neexistující měnu, validator chybu odchytí a program nespadne, nýbrž vypíše srozumitelné varování a dovolí pokračovat.
