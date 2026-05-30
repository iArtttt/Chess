using Chess.Enums;

namespace Chess.Pieces
{
    internal class King : Piece
    {
        
        public King(bool isBlack) : base(isBlack ? PiececeType.King | PiececeType.Black : PiececeType.King)
        {
            AbleMoves = PiecesAbleMoves.Round | PiecesAbleMoves.Сastling;
        }
        public override void Move()
        {
            base.Move();
            if (MovesCounter == 1) AbleMoves -= PiecesAbleMoves.Сastling;
        }
    }
}
