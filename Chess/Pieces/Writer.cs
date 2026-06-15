using Chess.Enums;

namespace Chess.Pieces
{
    internal static class Writer
    {
        private static Dictionary<WriterColors, string> Colors;
        static Writer()
        {
            Colors = new Dictionary<WriterColors, string>()
            {
                { WriterColors.Wight, "\x1b[48;2;230;230;230m" },
                { WriterColors.Gray, "\x1b[48;2;170;170;170m" },
                { WriterColors.DarkGray, "\x1b[48;2;130;130;130m" },
                { WriterColors.Black, "\x1b[48;2;0;0;000m" },
                { WriterColors.Yellow, "\x1b[48;2;250;220;040m" },
                { WriterColors.DarkYellow, "\x1b[48;2;208;192;050m" },
                { WriterColors.Blue, "\x1b[48;2;50;200;245m" },
                { WriterColors.Red, "\x1b[48;2;245;48;48m" },
                { WriterColors.Green, "\x1b[48;2;50;210;72m" },
            };
        }

        public static void WriteOnPosition(int line, int collum, string text)
        {
            Console.SetCursorPosition(collum, line);
            Console.Write(text);
            Console.ResetColor();
        }
    }
}
