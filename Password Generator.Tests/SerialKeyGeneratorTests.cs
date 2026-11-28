using Password_Generator.Generators;

namespace Password_Generator.Tests;

[TestClass]
public sealed class SerialKeyGeneratorTests
{
    [TestMethod]
    public void Generate_FormatsGroupsAndUsesOnlyEnabledCharacters()
    {
        SerialKeyGenerator generator = new()
        {
            Length = 3,
            Size = 4,
            UseLetters = false,
            UseBigLetters = false,
            UseDigits = true,
            UseSymbols = false
        };

        string key = generator.Generate();

        Assert.AreEqual(14, key.Length);
        Assert.AreEqual(2, key.Count(character => character == '-'));
        Assert.IsTrue(key.Where(character => character != '-').All(char.IsDigit));
    }

    [TestMethod]
    public void Generate_RejectsNonPositiveGroupSize()
    {
        SerialKeyGenerator generator = new() { Length = 2, Size = 0 };

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => generator.Generate());
    }

    [TestMethod]
    public void Generate_RequiresEveryTypeAndUniqueCharactersWithinEachGroup()
    {
        SerialKeyGenerator generator = new()
        {
            Length = 4,
            Size = 4,
            UseLetters = true,
            UseBigLetters = true,
            UseDigits = true,
            RequireEachCharacterType = true,
            AvoidRepeatingCharacters = true
        };

        string[] groups = generator.Generate().Split('-');

        Assert.AreEqual(4, groups.Length);
        foreach (string group in groups)
        {
            Assert.IsTrue(group.Any(char.IsLower));
            Assert.IsTrue(group.Any(char.IsUpper));
            Assert.IsTrue(group.Any(char.IsDigit));
            Assert.AreEqual(group.Length, group.Distinct().Count());
        }
    }

    [TestMethod]
    public void Generate_RejectsGroupTooShortForRequiredTypes()
    {
        SerialKeyGenerator generator = new()
        {
            Length = 2,
            Size = 2,
            UseLetters = true,
            UseBigLetters = true,
            UseDigits = true,
            RequireEachCharacterType = true
        };

        Assert.ThrowsExactly<InvalidOperationException>(() => generator.Generate());
    }
}
