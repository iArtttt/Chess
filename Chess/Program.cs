using Chess;
using System.Text;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.Unicode;
        Console.CursorVisible = false;
        //int x = Console.LargestWindowHeight;
        //int y = Console.LargestWindowWidth;
        ////Console.WindowHeight = 30;
        ////Console.WindowWidth = 30;
        //Console.SetWindowSize(20, 20);
        //int curs = Console.CursorSize;

        //Console.ReadLine();
        //Console.CursorSize = 25;
        //Console.Write("Press");
        //Console.ReadLine();
        //Console.ReadKey(true);
        //Console.SetBufferSize(y,x);
        //Console.SetWindowPosition(10,10);
        //board.PrintBoard();
        //board.PrintPieces();

        #region COLORS

        //Console.Write("\x1b[38;2;50;250;150m");
        //Console.WriteLine("This is a custom RGB color background and text!");
        //Console.ReadLine();
        //Console.Write("\x1b[48;2;150;50;000m");
        //Console.WriteLine("    [ 000 ]    ");
        //Console.Write("\x1b[48;2;150;50;50m");
        //Console.WriteLine("    [ 050 ]    ");
        //Console.Write("\x1b[48;2;150;50;100m");
        //Console.WriteLine("    [ 100 ]    ");
        //Console.Write("\x1b[48;2;150;50;150m");
        //Console.WriteLine("    [ 150 ]    ");
        //Console.Write("\x1b[48;2;150;50;200m");
        //Console.WriteLine("    [ 200 ]    ");
        ////Console.Clear();
        //// Reset colors back to default
        //Console.Write("\x1b[0m");
        //Console.ReadLine();

        #endregion

        ChessGame game = new ChessGame();
        game.StartGame();

        //ChessBoard board = new ChessBoard();
        //board.Print();
        //Console.ReadKey(true);
        //board.Move();
        //board.Print();

        //board.PrintBoard();
        //board.PrintPieces();

        Console.SetCursorPosition(0, 10);
        
    }
    
}
