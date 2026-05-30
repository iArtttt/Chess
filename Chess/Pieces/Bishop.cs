using Chess.Enums;

namespace Chess.Pieces
{
    internal class Bishop : Piece
    {
        public Bishop(bool isBlack) : base(isBlack ? PiececeType.Bishop | PiececeType.Black : PiececeType.Bishop)
        {
            AbleMoves = PiecesAbleMoves.Diogonal;
        }

    }
}
