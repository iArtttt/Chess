using Chess.Enums;

namespace Chess.Pieces
{
    internal class Knite : Piece
    {
        public Knite(bool isBlack) : base(isBlack ? PiececeType.Knite | PiececeType.Black : PiececeType.Knite)
        {
            AbleMoves = PiecesAbleMoves.GMove;
        }
    }
}
