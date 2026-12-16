namespace Lab3.Task4_Proxy;

public class SmartTextChecker : ISmartTextReader
{
    private readonly ISmartTextReader _reader;

    public SmartTextChecker(ISmartTextReader reader)
    {
        _reader = reader;
    }

    public char[][] ReadText(string filePath)
    {
        Console.WriteLine($"[Checker] Opening file: {Path.GetFileName(filePath)}");
        char[][] data = _reader.ReadText(filePath);
        Console.WriteLine("[Checker] File read successfully.");

        int totalChars = 0;
        foreach (var line in data)
        {
            totalChars += line.Length;
        }

        Console.WriteLine($"[Checker] Lines: {data.Length}, Chars: {totalChars}");
        Console.WriteLine($"[Checker] Closing file: {Path.GetFileName(filePath)}");

        return data;
    }
}
