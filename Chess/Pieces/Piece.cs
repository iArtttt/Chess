using Chess.Enums;

internal abstract class Piece
{
    public bool IsUnderAttak { get; set; }
    public PiececeType Icon {  get; private set; }
    public PiecesAbleMoves AbleMoves { get; protected set; }
    public Piece(PiececeType icon)
    {
        Icon = icon;
        Position = (-1, -1);
    }

    public int MovesCounter { get; private set; }
    public (int Line, int Collum) Position { get;  set; }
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
