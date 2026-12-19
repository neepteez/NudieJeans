using System.Security.Cryptography;

namespace Reparationstavlan.Api.Auth;

/// <summary>Skapar engångskoder som butiken ger till en ny kund.</summary>
public static class ActivationCodes
{
    // Utan tecken som lätt förväxlas (I, L, O, 0, 1).
    public const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
    public const int Length = 8;

    public static string Generate()
    {
        var chars = new char[Length];
        for (var i = 0; i < Length; i++)
        {
            chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        }
        return new string(chars);
    }
}
