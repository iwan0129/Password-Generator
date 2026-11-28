using Password_Generator.Generators;

namespace Password_Generator.Tests;

[TestClass]
public sealed class PasswordGeneratorTests
{
    [TestMethod]
    public void Generate_UsesOnlyEnabledCharactersAndRequestedLength()
    {
        PasswordGenerator generator = new()
        {
            Length = 64,
            UseLetters = false,
            UseBigLetters = false,
            UseDigits = true,
            UseSymbols = false
        };

        string password = generator.Generate();

        Assert.AreEqual(64, password.Length);
        Assert.IsTrue(password.All(char.IsDigit));
    }

    [TestMethod]
    public void Generate_RejectsMissingCharacterTypes()
    {
        PasswordGenerator generator = new() { Length = 12 };
        generator.UseLetters = false;
        generator.UseBigLetters = false;
        generator.UseDigits = false;

        Assert.ThrowsExactly<InvalidOperationException>(() => generator.Generate());
    }

    [TestMethod]
    public void Generate_RejectsNonPositiveLength()
    {
        PasswordGenerator generator = new() { Length = 0 };

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => generator.Generate());
    }

    [TestMethod]
    public void Generate_RequiresEverySelectedCharacterType()
    {
        PasswordGenerator generator = new()
        {
            Length = 12,
            UseLetters = true,
            UseBigLetters = true,
            UseDigits = true,
            RequireEachCharacterType = true
        };

        string password = generator.Generate();

        Assert.IsTrue(password.Any(char.IsLower));
        Assert.IsTrue(password.Any(char.IsUpper));
        Assert.IsTrue(password.Any(char.IsDigit));
    }

    [TestMethod]
    public void Generate_ExcludesAmbiguousCharactersAndRepeats()
    {
        PasswordGenerator generator = new()
        {
            Length = 10,
            UseLetters = true,
            UseBigLetters = true,
            UseDigits = true,
            ExcludeAmbiguousCharacters = true,
            AvoidRepeatingCharacters = true
        };

        string password = generator.Generate();

        Assert.IsFalse(password.Any("0O1Il".Contains));
        Assert.AreEqual(password.Length, password.Distinct().Count());
    }

    [TestMethod]
    public void Generate_RejectsLengthTooShortForRequiredTypes()
    {
        PasswordGenerator generator = new()
        {
            Length = 2,
            UseLetters = true,
            UseBigLetters = true,
            UseDigits = true,
            RequireEachCharacterType = true
        };

        Assert.ThrowsExactly<InvalidOperationException>(() => generator.Generate());
    }

    [TestMethod]
    public void Generate_RejectsLengthLargerThanUniqueCharacterPool()
    {
        PasswordGenerator generator = new()
        {
            Length = 27,
            UseLetters = true,
            UseBigLetters = false,
            UseDigits = false,
            UseSymbols = false,
            AvoidRepeatingCharacters = true
        };

        Assert.ThrowsExactly<InvalidOperationException>(() => generator.Generate());
    }
}
