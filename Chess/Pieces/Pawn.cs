using Chess.Enums;

namespace Chess.Pieces
{
    internal class Pawn : Piece
    {
        public Pawn(bool isBlack) : base(isBlack ? PiececeType.Pawn | PiececeType.Black : PiececeType.Pawn)
        {
            AbleMoves = PiecesAbleMoves.OneStep | PiecesAbleMoves.TwoStep;
        }
        public override void Move()
        {
            if (MovesCounter == 0) AbleMoves -= PiecesAbleMoves.TwoStep;
            base.Move();
        }
    }
}
