using Chess.Enums;
using Chess.Pieces;

internal class ChessBoard
{
    public static Dictionary<PiececeType, string> Icons;
    internal Piece?[,] Board {  get; private set; }
    internal King BlackKing { get; private set; }
    internal King WightKing { get; private set; }
    internal Piece? this[int line, int collum]
    {
        get
        {
            if (line < _length && line >= 0 &&
                collum < _length && collum >= 0)
                return Board[line, collum];
            return null;
        }
        set
        {
            if (line < _length && line >= 0 &&
                collum < _length && collum >= 0)
            {
                if (value != null && value.Position != (-1, -1))
                    Board[value.Position.Line, value.Position.Collum] = null;

                Board[line, collum] = value;
                value?.SetPosition(line, collum);
            }
        }
    }
    internal Piece? this[(int Line, int Collum) position] 
    {
        get => this[position.Line, position.Collum];
        set => this[position.Line, position.Collum] = value;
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
    
    internal void BoardUpdate(int line, int collum, Action<int, int, bool>? pieceAction = null) => 
        BoardUpdate(line, collum, ConsoleColor.White, ConsoleColor.Black, pieceAction, true);
    internal void BoardUpdate((int Line, int Collum) cursorPosition, Action<int, int, bool>? pieceAction = null) => 
        BoardUpdate(cursorPosition.Line, cursorPosition.Collum, ConsoleColor.White, ConsoleColor.Black, pieceAction, true);
    internal void BoardUpdate((int Line, int Collum) cursorPosition, ConsoleColor light, ConsoleColor dark, Action<int, int, bool>? pieceAction = null, bool toClear = false) => 
        BoardUpdate(cursorPosition.Line, cursorPosition.Collum, light, dark, pieceAction, toClear);

    internal void BoardUpdate(int line, int collum, ConsoleColor light, ConsoleColor dark, Action<int, int, bool>? pieceAction = null, bool toClear = false)
    {
        if (toClear)
        {
            light = ConsoleColor.White;
            dark = ConsoleColor.Black;
        }

        Console.SetCursorPosition(collum * 2, line);

        Console.BackgroundColor = (line + collum) % 2 == 0 ? light : dark;

        if (Board[line, collum] != null)
        {
            Console.Write($"{Board[line, collum]} ");
            pieceAction?.Invoke(line, collum, toClear);
        }
        else
            Console.Write("  ");


        Console.ResetColor();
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
        this[line, 0] = new Rook(isBlack);
        this[line, 1] = new Knite(isBlack);
        this[line, 2] = new Bishop(isBlack);
        this[line, 3] = new Queen(isBlack);
        this[line, 4] = new King(isBlack);
        this[line, 5] = new Bishop(isBlack);
        this[line, 6] = new Knite(isBlack);
        this[line, 7] = new Rook(isBlack);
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
