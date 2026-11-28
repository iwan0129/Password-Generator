namespace Password_Generator.Generators;

internal sealed class PinCodeGenerator : StringBasedGenerator
{
    public int Length { get; set; } = 6;

    public override bool UseBigLetters { get; set; }

    public override bool UseDigits { get; set; } = true;

    public override bool UseLetters { get; set; }

    public override bool UseSpace { get; set; }

    public override bool UseSymbols { get; set; }

    public override string Generate()
    {
        if (Length < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(Length), "PIN length must be at least one.");
        }

        UseLetters = false;
        UseBigLetters = false;
        UseDigits = true;
        UseSymbols = false;
        UseSpace = false;

        return GenerateToken(Length);
    }
}
