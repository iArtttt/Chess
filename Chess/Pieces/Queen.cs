using Chess.Enums;

namespace Chess.Pieces
{
    internal class Queen : Piece
    {
        public Queen(bool isBlack) : base(isBlack ? PiececeType.Queen | PiececeType.Black : PiececeType.Queen)
        {
            AbleMoves = PiecesAbleMoves.QueenMove;
        }
    }
}
