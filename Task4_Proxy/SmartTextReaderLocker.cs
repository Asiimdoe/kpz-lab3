using System.Text.RegularExpressions;

namespace Lab3.Task4_Proxy;

public class SmartTextReaderLocker : ISmartTextReader
{
    private readonly ISmartTextReader _reader;
    private readonly Regex _denyRegex;

    public SmartTextReaderLocker(ISmartTextReader reader, string denyPattern)
    {
        _reader = reader;
        _denyRegex = new Regex(denyPattern, RegexOptions.IgnoreCase);
    }

    public char[][] ReadText(string filePath)
    {
        if (_denyRegex.IsMatch(filePath))
        {
            Console.WriteLine("Access denied!");
            return Array.Empty<char[]>();
        }

        return _reader.ReadText(filePath);
    }
}
