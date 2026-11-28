namespace Password_Generator.Generators;

internal sealed class PasswordGenerator : StringBasedGenerator
{
    public int Length { get; set; } = 20;

    public override bool UseBigLetters { get; set; } = true;

    public override bool UseDigits { get; set; } = true;

    public override bool UseLetters { get; set; } = true;

    public override bool UseSpace { get; set; }

    public override bool UseSymbols { get; set; }

    public override string Generate()
    {
        if (Length < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(Length), "Password length must be at least one.");
        }

        return GenerateToken(Length);
    }
}
