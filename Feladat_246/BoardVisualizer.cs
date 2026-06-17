namespace Feladat_246;

public static class BoardVisualizer
{
    private static readonly Dictionary<int, ConsoleColor> ColorMap = new()
    {
        { 0, ConsoleColor.Black },
        { 1, ConsoleColor.Green },
        { 2, ConsoleColor.Red }
    };

    private static readonly ConsoleColor _defaultBg = Console.BackgroundColor;

    public static void Render(int[] fields)
    {
        Console.Clear();

        // Felső sor: 0, 1, 2
        Console.WriteLine("|---|---|---|");
        PrintCell(fields, 0); PrintCell(fields, 1); PrintCell(fields, 2); Console.WriteLine("|");
        Console.WriteLine("|---|---|---|");

        // Középső rész: 3-as cella
        Console.Write("    "); PrintCell(fields, 3); Console.WriteLine("|");
        Console.WriteLine("|---|---|");

        // Középső rész: 4, 5 cellák
        PrintCell(fields, 4); PrintCell(fields, 5); Console.WriteLine("|");
        Console.WriteLine("|---|---|");

        // Középső rész: 6-os cella
        Console.Write("    "); PrintCell(fields, 6); Console.WriteLine("|");
        Console.WriteLine("|---|---|---|");

        // Alsó sor: 7, 8, 9
        PrintCell(fields, 7); PrintCell(fields, 8); PrintCell(fields, 9); Console.WriteLine("|");
        Console.WriteLine("|---|---|---|");
    }

    private static void PrintCell(int[] fields, int index)
    {
        int value = fields[index];

        // Biztonsági ellenőrzés, ha a szótárban nincs benne az érték, alapértelmezett szín lesz
        ConsoleColor bgColor = ColorMap.GetValueOrDefault(value, _defaultBg);

        Console.Write("|");
        Console.BackgroundColor = bgColor;
        Console.Write($" {index} ");
        Console.BackgroundColor = _defaultBg; // Azonnal visszaállítjuk
    }
}