using System.Text.RegularExpressions;

namespace LR442;

public class StringProcessor
{
    private string original;
    private string corrected;

    public StringProcessor(string line)
    {
        original = line;
        corrected = Process(line);
    }

    private string Process(string s)
    {
        MatchCollection matches = Regex.Matches(s, @"[A-Za-zА-Яа-яЁё]+");

        if (matches.Count == 0)
            return s;

        Match longest = matches[0];

        foreach (Match m in matches)
        {
            if (m.Length > longest.Length)
                longest = m;
        }

        return s.Substring(0, longest.Index) +
               "#######" +
               s.Substring(longest.Index + longest.Length);
    }

    public void Print()
    {
        Console.WriteLine($"Исходная строка:      {original}");
        Console.WriteLine($"Скорректированная:    {corrected}");
        Console.WriteLine();
    }
}