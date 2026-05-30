namespace Chess.Enums
{
    [Flags]
    public enum PiececeType
    {
        Black = 1,
        King = 2,
        Pawn = 4,
        Knite = 8,
        Bishop = 16,
        Rook = 32,
        Queen = 64,
    }
}