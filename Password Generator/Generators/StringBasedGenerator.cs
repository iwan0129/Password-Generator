using System.Security.Cryptography;

namespace Password_Generator.Generators;

internal abstract class StringBasedGenerator : IGenerator<string>
{
    private const string AmbiguousCharacters = "0O1Il";

    public const string BigLetters = "QWERTYUIOPASDFGHJKLZXCVBNM";
    public const string Digits = "1234567890";
    public const string Letters = "qwertyuiopasdfghjklzxcvbnm";
    public const string Symbols = @"!@#$%^&*()_+-=\|{}[]:;/.>?<`~";

    public abstract bool UseBigLetters { get; set; }

    public abstract bool UseDigits { get; set; }

    public abstract bool UseLetters { get; set; }

    public abstract bool UseSpace { get; set; }

    public abstract bool UseSymbols { get; set; }

    public bool ExcludeAmbiguousCharacters { get; set; }

    public bool RequireEachCharacterType { get; set; }

    public bool AvoidRepeatingCharacters { get; set; }

    public abstract string Generate();

    protected string GenerateToken(int length)
    {
        List<string> characterSets = new();

        if (UseLetters)
        {
            characterSets.Add(GetAvailableCharacters(Letters));
        }

        if (UseBigLetters)
        {
            characterSets.Add(GetAvailableCharacters(BigLetters));
        }

        if (UseDigits)
        {
            characterSets.Add(GetAvailableCharacters(Digits));
        }

        if (UseSymbols)
        {
            characterSets.Add(GetAvailableCharacters(Symbols));
        }

        if (characterSets.Count == 0)
        {
            throw new InvalidOperationException("Enable at least one character type before generating.");
        }

        if (RequireEachCharacterType && length < characterSets.Count)
        {
            throw new InvalidOperationException(
                $"Length must be at least {characterSets.Count} to include every selected character type.");
        }

        string characters = string.Concat(characterSets);
        if (AvoidRepeatingCharacters && length > characters.Distinct().Count())
        {
            throw new InvalidOperationException(
                "Length cannot exceed the available unique characters when repeats are disabled.");
        }

        List<(char Value, bool IsRequired)> result = new(length);
        List<char> availableCharacters = characters.Distinct().ToList();

        if (RequireEachCharacterType)
        {
            foreach (string characterSet in characterSets)
            {
                char requiredCharacter = GetRandomCharacter(characterSet);
                result.Add((requiredCharacter, true));

                if (AvoidRepeatingCharacters)
                {
                    availableCharacters.Remove(requiredCharacter);
                }
            }
        }

        while (result.Count < length)
        {
            string pool = AvoidRepeatingCharacters
                ? new string(availableCharacters.ToArray())
                : characters;
            char character = GetRandomCharacter(pool);
            result.Add((character, false));

            if (AvoidRepeatingCharacters)
            {
                availableCharacters.Remove(character);
            }
        }

        for (int i = result.Count - 1; i > 0; i--)
        {
            int swapIndex = RandomNumberGenerator.GetInt32(i + 1);
            (result[i], result[swapIndex]) = (result[swapIndex], result[i]);
        }

        bool spaceUsed = false;
        for (int i = 1; i < result.Count - 1; i++)
        {
            if (UseSpace && !result[i].IsRequired && (!AvoidRepeatingCharacters || !spaceUsed)
                && RandomNumberGenerator.GetInt32(characters.Length + 1) == characters.Length)
            {
                result[i] = (' ', false);
                spaceUsed = true;
            }
        }

        return new string(result.Select(item => item.Value).ToArray());
    }

    private string GetAvailableCharacters(string characters)
    {
        return ExcludeAmbiguousCharacters
            ? new string(characters.Where(character => !AmbiguousCharacters.Contains(character)).ToArray())
            : characters;
    }

    private static char GetRandomCharacter(string characters)
    {
        return characters[RandomNumberGenerator.GetInt32(characters.Length)];
    }
}
