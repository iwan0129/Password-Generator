using Password_Generator.Generators;

namespace Password_Generator.Tests;

[TestClass]
public sealed class PinCodeGeneratorTests
{
    [TestMethod]
    public void Generate_UsesOnlyDigitsAndRequestedLength()
    {
        PinCodeGenerator generator = new() { Length = 8 };

        string pin = generator.Generate();

        Assert.AreEqual(8, pin.Length);
        Assert.IsTrue(pin.All(char.IsDigit));
    }

    [TestMethod]
    public void Generate_AlwaysUsesDigitCharacterSet()
    {
        PinCodeGenerator generator = new()
        {
            Length = 8,
            UseLetters = true,
            UseDigits = false,
            UseSymbols = true,
            UseSpace = true
        };

        string pin = generator.Generate();

        Assert.IsTrue(pin.All(char.IsDigit));
    }

    [TestMethod]
    public void Generate_CanAvoidRepeatedDigits()
    {
        PinCodeGenerator generator = new()
        {
            Length = 10,
            AvoidRepeatingCharacters = true
        };

        string pin = generator.Generate();

        Assert.AreEqual(10, pin.Distinct().Count());
    }

    [TestMethod]
    public void Generate_RejectsLengthLargerThanUniqueDigitPoolWhenRepeatsAreDisabled()
    {
        PinCodeGenerator generator = new()
        {
            Length = 11,
            AvoidRepeatingCharacters = true
        };

        Assert.ThrowsExactly<InvalidOperationException>(() => generator.Generate());
    }

    [TestMethod]
    public void Generate_RejectsNonPositiveLength()
    {
        PinCodeGenerator generator = new() { Length = 0 };

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => generator.Generate());
    }
}
