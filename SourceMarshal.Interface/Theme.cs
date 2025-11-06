using Spectre.Console;

namespace SourceMarshal.Interface;

internal static class Theme
{
    public static class Colors
    {
        public const int Count = 5;

        public static readonly Color Emerald = new(0x3F, 0xCA, 0x7E);

        public static readonly Color FrenchGray = new(0xBB, 0xB5, 0xBD);

        public static readonly Color VividSkyBlue = new(0x1F, 0xCE, 0xFF);

        public static readonly Color Amethyst = new(0xB9, 0xA5, 0xE0);

        public static readonly Color CoralPink = new(0xFF, 0x9B, 0x85);

        public static IEnumerable<Color> Palette()
        {
            yield return Emerald;
            yield return VividSkyBlue;
            yield return CoralPink;
            yield return Amethyst;
            yield return FrenchGray;
        }
    }

    public static class Styles
    {
        public static readonly Style Emerald = new(Colors.Emerald);

        public static readonly Style FrenchGray = new(Colors.FrenchGray);

        public static readonly Style VividSkyBlue = new(Colors.VividSkyBlue);

        public static readonly Style Amethyst = new(Colors.Amethyst);

        public static readonly Style CoralPink = new(Colors.CoralPink);
    }
}