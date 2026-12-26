using System;
using System.Text.RegularExpressions;

public class UrlChecker
{
    public static (int passed, int total) EvaluateUrl(string url)
    {
        int total = 10;
        int passed = 0;

        if (string.IsNullOrWhiteSpace(url))
            return (0, total);

        if (Regex.IsMatch(url, @"^https?://", RegexOptions.IgnoreCase))
            passed++;

        if (Regex.IsMatch(url, @"^https?://[^/\s?#]+", RegexOptions.IgnoreCase))
            passed++;

        if (Regex.IsMatch(url, @"^https?://(?:[a-z0-9-]+\.)+[a-z]{2,}(?:[:/?#]|$)", RegexOptions.IgnoreCase))
            passed++;

        if (!Regex.IsMatch(url, @"[\s\x00-\x1F\x7F]"))
            passed++;

        if (!Regex.IsMatch(url, @"(?i)(?:hxxp|ftp|javascript|data):"))
            passed++;

        if (!Regex.IsMatch(url, @"^https?://[^/\s?#]+@[^/\s?#]+", RegexOptions.IgnoreCase))
            passed++;

        if (!Regex.IsMatch(url, @"(.)\1{3,}"))
            passed++;

        if (!Regex.IsMatch(url, @":\d+") || Regex.IsMatch(url, @"^https?://[^/\s?#]+:(?:[1-9]\d{0,3}|[1-5]\d{4}|6[0-4]\d{3}|65[0-4]\d{2}|655[0-2]\d|6553[0-5])(?:[/?#]|$)", RegexOptions.IgnoreCase))
            passed++;

        if (!Regex.IsMatch(url, @"^https?://[^/?#]+/[^\s?#]*//"))
            passed++;

        if (url.Length >= 10 && url.Length <= 2048)
            passed++;

        return (passed, total);
    }

    public static void Main()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("======= Validador De URL =======");
        Console.WriteLine("by NeonGhost");
        Console.WriteLine("==================================");
        Console.ResetColor();

        Console.Write("Digite a URL: ");
        string url = Console.ReadLine() ?? string.Empty;

        var (passed, total) = EvaluateUrl(url);

        if (passed == total)
            Console.WriteLine("Valida");
        else if (passed >= 6)
            Console.WriteLine("Parcial");
        else
            Console.WriteLine("Invalida");

        Console.WriteLine($"Caracteres: {url.Length}");
        Console.WriteLine($"Testes: {total}");
        Console.WriteLine($"Aprovados: {passed}");
    }
}
