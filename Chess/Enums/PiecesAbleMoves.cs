namespace Chess.Enums
{
    [Flags]
    internal enum PiecesAbleMoves
    {
        OneStep = 1,
        TwoStep = 2,
        Round = 4,
        Linear = 8,
        Diogonal = 16,
        QueenMove = Linear | Diogonal,
        GMove = 32,
        Сastling = 64,
    }
}
