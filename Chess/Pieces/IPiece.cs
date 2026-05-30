using Chess.Enums;

namespace Chess.Pieces
{
    internal interface IPiece
    {
        PiececeType Icon { get; protected set; }
        (int Line, int Collum) Position { get; protected set; }
        void Move();
    }
}
