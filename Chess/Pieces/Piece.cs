using Chess.Enums;
using Chess.Pieces;

internal abstract class Piece //: IPiece
{
    public bool IsUnderAttak { get; set; }
    public PiececeType Icon {  get; private set; }
    public PiecesAbleMoves AbleMoves { get; protected set; }
    public Piece(PiececeType icon) => Icon = icon;
    public int MovesCounter { get; private set; }
    public (int Line, int Collum) Position { get; private set; }
    public void SetPosition(int line, int collum) => Position = (line, collum);
    public virtual void Move()
    {
        MovesCounter++;
    }
    public override string ToString()
    {
        return ChessBoard.Icons[Icon];
    }
}
