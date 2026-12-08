using System.Security.Cryptography;

namespace QuizApp.Domain.Shared;

public static class CodeGenerator
{
    // 36 characters: a-z and 0-9. No uppercase to avoid case-sensitivity confusion in URLs.
    private const string Chars = "abcdefghijklmnopqrstuvwxyz0123456789";

    public static string Generate(int length = 8)
    {
        var bytes = new byte[length];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);

        var result = new char[length];
        for (int i = 0; i < length; i++)
        {
            result[i] = Chars[bytes[i] % Chars.Length];
        }

        return new string(result);
    }
}