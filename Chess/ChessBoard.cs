using Chess.Enums;
using Chess.Pieces;

internal class ChessBoard
{
    public static Dictionary<PiececeType, string> Icons;
    //private List<Piece> Pieces = new List<Piece>();
    internal Piece?[,] Board {  get; private set; }
    internal King BlackKing { get; private set; }
    internal King WightKing { get; private set; }
    internal Piece? this[int i, int j] 
    { 
        get => Board[i, j]; 
        set 
        {
            Board[i, j] = value;
            value?.SetPosition(i, j);
        } }
    internal Piece? this[(int Line, int Collum) position] 
    {
        get 
        { 
            if(position.Line < _length && position.Line > 0 && 
                position.Collum < _length && position.Collum > 0)
                return Board[position.Line, position.Collum]; 
            return null;
        }
        set
        {
            if (position.Line < _length && position.Line > 0 && 
                position.Collum < _length && position.Collum > 0)
            {
                Board[position.Line, position.Collum] = value;
                value?.SetPosition(position.Line, position.Collum);
            }
        }
    }
    private readonly int _length;
    public int Length => _length;
    static ChessBoard()
    {
        Icons = new Dictionary<PiececeType, string>
        {
            { PiececeType.King, "\u2654" },
            { PiececeType.Queen, "\u2655" },
            { PiececeType.Rook, "\u2656" },
            { PiececeType.Bishop, "\u2657" },
            { PiececeType.Knite, "\u2658" },
            { PiececeType.Pawn, "\u2659" },
            { PiececeType.Black | PiececeType.King, "\u265A" },
            { PiececeType.Black | PiececeType.Queen, "\u265B" },
            { PiececeType.Black | PiececeType.Rook, "\u265C" },
            { PiececeType.Black | PiececeType.Bishop, "\u265D" },
            { PiececeType.Black | PiececeType.Knite, "\u265E" },
            { PiececeType.Black | PiececeType.Pawn, "\u265F" }
        };
    }
    public ChessBoard()
    {
        _length = 8;
        Board = new Piece[_length, _length];
        FillBoard();
    }
    public void Move()
    {
        //Board[1, 0].Move();
        Board[3,0] = Board[1, 0];
        Board[1, 0] = null;
        //Pieces[0].Move();
    }
    private void FillBoard()
    {
        AddMain(0, true);
        AddMain(7, false);

        BlackKing = (King)Board[0, 4]!;
        WightKing = (King)Board[7, 4]!;

        AddPawns(1, true);
        AddPawns(6, false);

    }
    private void AddMain(int line, bool isBlack)
    {
        Board[line, 0] = new Rook(isBlack);
        Board[line, 1] = new Knite(isBlack);
        Board[line, 2] = new Bishop(isBlack);
        Board[line, 3] = new Queen(isBlack);
        Board[line, 4] = new King(isBlack);
        Board[line, 5] = new Bishop(isBlack);
        Board[line, 6] = new Knite(isBlack);
        Board[line, 7] = new Rook(isBlack);
    }
    private void AddPawns(int line, bool isBlack = false, int count = 8)
    {
        for (int i = 0; i < count; i++)
        {
            Board[line, i] = new Pawn(isBlack);
        }
    }
    public void ResetBoard()
    {
        Cross((i,j) => Board[i,j] = null);
        FillBoard();
    }
    public void Print()
    {
        Cross((i, j) =>
        {
            Console.SetCursorPosition(j * 2, i);
            if ((i + j) % 2 == 0)
                Console.BackgroundColor = ConsoleColor.White;
            Console.Write(Board[i, j] != null ? Board[i, j] + " " : "  ");
            Console.ResetColor();
        });
    }
    private void Cross(Action<int, int> action)
    {
        for (int i = 0; i < _length; i++)
        {
            for (int j = 0; j < _length; j++)
            {
                action(i, j);
            }

        }
    }
}
