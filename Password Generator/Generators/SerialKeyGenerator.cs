namespace Password_Generator.Generators;

internal sealed class SerialKeyGenerator : StringBasedGenerator
{
    public int Length { get; set; } = 4;

    public int Size { get; set; } = 5;

    public override bool UseBigLetters { get; set; } = true;

    public override bool UseDigits { get; set; } = true;

    public override bool UseLetters { get; set; } = true;

    public override bool UseSpace { get; set; }

    public override bool UseSymbols { get; set; }

    public override string Generate()
    {
        if (Length < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(Length), "Serial key must have at least one group.");
        }

        if (Size < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(Size), "Each serial key group must contain at least one character.");
        }

        char[] key = new char[checked((Length * Size) + Length - 1)];
        int offset = 0;

        for (int group = 0; group < Length; group++)
        {
            string token = GenerateToken(Size);
            token.CopyTo(0, key, offset, token.Length);
            offset += token.Length;

            if (group < Length - 1)
            {
                key[offset++] = '-';
            }
        }

        return new string(key);
    }
}
