using Chess.Enums;

namespace Chess.Pieces
{
    internal class Rook : Piece
    {
        public Rook(bool isBlack) : base(isBlack ? PiececeType.Rook | PiececeType.Black : PiececeType.Rook)
        {
            AbleMoves = PiecesAbleMoves.Linear;
        }
    }
}
