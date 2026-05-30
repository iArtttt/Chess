using Chess.Enums;
using Chess.Pieces;

namespace Chess
{
    internal class ChessGame
    {
        private ChessBoard Board { get; set; }
        private (int Line, int Collum) CursorPosition { get; set; }
        private (int Line, int Collum) PrevCursorPosition { get; set; }
        private (int Line, int Collum) ToMove {  get; set; }
        private HashSet<(int Line, int Collum)> AbleMovements { get; set; } = new HashSet<(int, int)>();
        private bool _movementsToFeel = false;
        private bool _isSelected = false;
        private bool _whiteToMove = true;
        private bool _loker = false;

        public ChessGame()
        {
            Board = new ChessBoard();
            CursorPosition = (0, 0);
            ToMove = (-1, -1);
        }

        public void StartGame()
        {
            bool isEnd = false;
            ConsoleKey key = ConsoleKey.None;
            Board.Print();
            Update();

            //PrintTurn();
            WriteOnPosition(3, 20, _whiteToMove ? "White turn" : "Black turn");

            do
            {
                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.Escape)
                {
                    isEnd = true;
                    break;
                }
                MoveCursor(key);
                Update();
                isEnd = GameIsFinished();

            } while (!isEnd);
            
        }

        private void PrintTurn()
        {
            Console.SetCursorPosition(20, 3);
            string whosTurn = _whiteToMove ? "White turn" : "Black turn";
            Console.Write(whosTurn);
        }

        private bool GameIsFinished()
        {
            //if (Board.BlackKing.IsUnderAttak || Board.WightKing.IsUnderAttak) return true; 
            return false;
        }

        //private void Update()
        //{
        //    if (ToMove == (-1, -1))
        //    {
        //        Update(PrevCursorPosition.Line ,PrevCursorPosition.Collum);
        //        Update(CursorPosition.Line, CursorPosition.Collum, "\x1b[48;2;23;153;25m", "\x1b[48;2;30;100;30m");
        //    }
        //    else
        //    {
        //        Update(PrevCursorPosition.Line, PrevCursorPosition.Collum);
        //        Update(CursorPosition.Line, CursorPosition.Collum, "\x1b[48;2;23;153;25m", "\x1b[48;2;30;100;30m");

        //        Console.SetCursorPosition(0, 10);
        //        Console.Write("Else");
        //    }
        //}

        private void Update()
        {
            if (ToMove == (-1, -1))
            {
                BoardUpdate(PrevCursorPosition.Line, PrevCursorPosition.Collum);
                BoardUpdate(CursorPosition.Line, CursorPosition.Collum, ConsoleColor.Cyan, ConsoleColor.DarkCyan);
            }
            else
            {
                BoardUpdate(PrevCursorPosition.Line, PrevCursorPosition.Collum);
                PrintAbleMoves(ToMove.Line, ToMove.Collum);
                BoardUpdate(CursorPosition.Line, CursorPosition.Collum, ConsoleColor.Cyan, ConsoleColor.DarkCyan);
            }
        }
        //private void Update(int line, int collum, string light = "\x1b[48;2;100;100;100m", string dark = "\x1b[48;2;0;0;0m")
        //{
        //    Console.SetCursorPosition(collum * 2, line);
        //    if ((line + collum) % 2 == 0)
        //        Console.Write(light);
        //    else
        //        Console.Write(dark);

        //    Console.Write(Board[line, collum] != null
        //        ? Board[line, collum] + " "
        //        : "  ");
        //    Console.Write("\x1b[0m");
        //}
        private void BoardUpdate(int line, int collum)
            => BoardUpdate(line, collum, ConsoleColor.White, ConsoleColor.Black, true);
        private void BoardUpdate(int line, int collum, ConsoleColor light, ConsoleColor dark, bool toClear = false)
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
                PrintAbleMoves(line, collum, toClear);
            }
            else
                Console.Write("  ");


            Console.ResetColor();
        }

        private void PrintAbleMoves(int line, int collum, bool toClear = false)
        {
            var piece = Board[line, collum];
            if (piece == null || _loker) return;

            _loker = true;
            bool isBlack = piece.Icon.HasFlag(PiececeType.Black);
            int step = isBlack ? 1 : -1;

            switch (piece.AbleMoves)
            {
                case PiecesAbleMoves.TwoStep | PiecesAbleMoves.OneStep:

                    int lineToCheck = 0;
                    for (int i = 1; i < 3; i++)
                    {
                        lineToCheck = i * step + line;
                        if (IsInBoard(lineToCheck, collum) && Board[lineToCheck, collum] == null)
                        {
                            BoardUpdate(lineToCheck, collum, ConsoleColor.Yellow, ConsoleColor.DarkYellow, toClear);
                            if (_movementsToFeel) AbleMovements.Add((lineToCheck, collum));
                        }
                        else
                            break;
                    }
                    goto case PiecesAbleMoves.OneStep;

                case PiecesAbleMoves.OneStep:

                    if (IsInBoard(line + step, collum) && Board[line + step, collum] == null)
                    {
                        BoardUpdate(line + step, collum, ConsoleColor.Yellow, ConsoleColor.DarkYellow, toClear);
                        if (_movementsToFeel) AbleMovements.Add((line + step, collum));
                    }
                    for (int i = -1; i < 2; i += 2)
                    {
                        if (IsInBoard(line + step, collum + i) && Board[line + step, collum + i] != null
                            && isBlack != Board[line + step, collum + i]!.Icon.HasFlag(PiececeType.Black))
                        {
                            BoardUpdate(line + step, collum + i, ConsoleColor.Red, ConsoleColor.DarkRed, toClear);
                            if (_movementsToFeel) AbleMovements.Add((line + step, collum + i));
                        }
                    }

                    break;
                case PiecesAbleMoves.Round:

                    ShowRaycastMoves([1, 1, 1, 0, 0, -1, -1, -1], [1, 0, -1, 1, -1, 1, 0, -1], 1);

                    break;
                case PiecesAbleMoves.Linear:

                    ShowRaycastMoves([1, -1, 0, 0], [0, 0, 1, -1], Board.Length);
                    break;
                case PiecesAbleMoves.Diogonal:

                    ShowRaycastMoves([1, -1, -1, 1], [1, -1, 1, -1], Board.Length);

                    break;
                case PiecesAbleMoves.QueenMove:

                    ShowRaycastMoves([1, -1, 0, 0], [0, 0, 1, -1], Board.Length);
                    ShowRaycastMoves([1, -1, -1, 1], [1, -1, 1, -1], Board.Length);

                    break;
                case PiecesAbleMoves.GMove:

                    ShowRaycastMoves([2, 2, -2, -2, 1, 1, -1, -1], [1, -1, -1, 1, 2, -2, -2, 2], 1);

                    break;
                case PiecesAbleMoves.Сastling | PiecesAbleMoves.Round:
                    int[] collumOffsets = { -1, 1 };
                    for (int offset = 0; offset < collumOffsets.Length; offset++)
                    {
                        bool isAble = false;
                        for (int i = 1; i < Board.Length; i++)
                        {
                            int nextCollum = collum + (i * collumOffsets[offset]);
                            if(IsInBoard(line, nextCollum))
                            {
                                if (Board[line, nextCollum] == null) { }
                                else if (Board[line, nextCollum] is Rook rook)
                                {
                                    if (isBlack == rook.Icon.HasFlag(PiececeType.Black) && rook.MovesCounter == 0)
                                    {
                                        isAble = true;
                                        break;
                                    }
                                }
                                else
                                    break;
                            }
                            else
                                break;
                        }
                        if (isAble)
                            ShowRaycastMoves([0], [collumOffsets[offset]], 2);
                    }


                    goto case PiecesAbleMoves.Round;
                default:
                    break;
            }
            void ShowRaycastMoves(int[] lineOffsets, int[] collumOffsets, int count) 
            {
                if (lineOffsets.Length != collumOffsets.Length) throw new Exception("Arrays have diferend length");

                for (int j = 0; j < lineOffsets.Length; j++)
                {
                    for (int i = 1; i < count + 1; i++)
                    {
                        int nextLine = line + (i * lineOffsets[j]);
                        int nextCollum = collum + (i * collumOffsets[j]);

                        if (!ShowIsAbleToMove(nextLine, nextCollum, isBlack, toClear))
                        {
                            break; 
                        }
                    }
                }
            }
            _loker = false;
        }
        private bool ShowIsAbleToMove(int line, int collum, bool isBlack, bool toClear)
        {
            if (IsInBoard(line, collum))
            {
                Piece? piece = Board[line, collum];
                if (piece == null)
                {
                    BoardUpdate(line, collum, ConsoleColor.Yellow, ConsoleColor.DarkYellow, toClear);
                    if (_movementsToFeel) AbleMovements.Add((line, collum));
                    return true;
                }
                if (isBlack == !piece.Icon.HasFlag(PiececeType.Black))
                {
                    BoardUpdate(line, collum, ConsoleColor.Red, ConsoleColor.DarkRed, toClear);
                    if (_movementsToFeel) AbleMovements.Add((line, collum));
                }
            }
            return false;
        }
        private bool IsInBoard(int line, int collum) => line < Board.Length && line >= 0 && collum < Board.Length && collum >= 0;

        private bool CanMove() => AbleMovements.Contains((CursorPosition.Line, CursorPosition.Collum));

        private bool MovementsFill(int line, int collum)
        {
            _movementsToFeel = true;
            PrintAbleMoves(line, collum);
            _movementsToFeel = false;
            
            return AbleMovements.Count > 0;
        }
        private void MoveCursor(ConsoleKey key)
        {
            PrevCursorPosition = CursorPosition;
            switch (key)
            {
                
                case ConsoleKey.Enter:
                    if (_isSelected)
                    {
                        if (!CanMove()) return;
                            
                        PrintAbleMoves(CursorPosition.Line, CursorPosition.Collum, true);
                        PrintAbleMoves(ToMove.Line, ToMove.Collum, true);

                        Piece piece = Board[ToMove]!;
                        Board[CursorPosition] = piece;
                        Board[ToMove] = null;
                        BoardUpdate(ToMove.Line, ToMove.Collum);

                        if (piece is King king && king.MovesCounter == 0)
                        {
                            if (CursorPosition.Collum == ToMove.Collum + 2) Сastling(false);
                            else if (CursorPosition.Collum == ToMove.Collum - 2) Сastling(true);
                                
                        }
                        piece.Move();

                        WriteOnPosition(10, 0, " ".PadRight(20));

                        _whiteToMove = !_whiteToMove;
                            

                        ToMove = (-1, -1);
                        AbleMovements.Clear();
                        _isSelected = !_isSelected;

                        WriteOnPosition(3, 20, _whiteToMove ? "White turn" : "Black turn");
                        IsCheck();
                    }
                    else if (Board[CursorPosition] != null 
                        && Board[CursorPosition]!.Icon.HasFlag(PiececeType.Black) != _whiteToMove)
                    {
                        if (!MovementsFill(CursorPosition.Line, CursorPosition.Collum)) return;

                        ToMove = CursorPosition;
                        _isSelected = !_isSelected;

                        WriteOnPosition(10, 0, $"\x1b[38;2;24;212;11mMoving {Board[CursorPosition]!.Icon}");

                    }
                    break;

                case ConsoleKey.LeftArrow:
                    if (CursorPosition.Collum - 1 < 0)
                        CursorPosition = (CursorPosition.Line, Board.Length - 1);
                    else
                        CursorPosition = (CursorPosition.Line, CursorPosition.Collum - 1);
                    break;
                
                case ConsoleKey.UpArrow:
                    if (CursorPosition.Line - 1 < 0)
                        CursorPosition = (Board.Length - 1, CursorPosition.Collum);
                    else
                        CursorPosition = (CursorPosition.Line - 1, CursorPosition.Collum);
                    break;

                case ConsoleKey.RightArrow:
                    if (CursorPosition.Collum + 1 > Board.Length - 1)
                        CursorPosition = (CursorPosition.Line, 0);
                    else
                        CursorPosition = (CursorPosition.Line, CursorPosition.Collum + 1);
                    break;

                case ConsoleKey.DownArrow:
                    if (CursorPosition.Line + 1 > Board.Length - 1)
                        CursorPosition = (0, CursorPosition.Collum);
                    else
                        CursorPosition = (CursorPosition.Line + 1, CursorPosition.Collum);
                    break;

                case ConsoleKey.W:
                    goto case ConsoleKey.UpArrow;
                case ConsoleKey.A:
                    goto case ConsoleKey.LeftArrow;
                case ConsoleKey.S:
                    goto case ConsoleKey.DownArrow;
                case ConsoleKey.D:
                    goto case ConsoleKey.RightArrow;

                case ConsoleKey.H:
                    break;

                case ConsoleKey.Spacebar:
                    goto case ConsoleKey.Enter;

                case ConsoleKey.NumPad0:
                    goto case ConsoleKey.Enter;
                case ConsoleKey.NumPad1:
                    break;
                case ConsoleKey.NumPad2:
                    goto case ConsoleKey.DownArrow;
                case ConsoleKey.NumPad3:
                    break;
                case ConsoleKey.NumPad4:
                    goto case ConsoleKey.LeftArrow;
                case ConsoleKey.NumPad5:
                    break;
                case ConsoleKey.NumPad6:
                    goto case ConsoleKey.RightArrow;
                case ConsoleKey.NumPad7:
                    break;
                case ConsoleKey.NumPad8:
                    goto case ConsoleKey.UpArrow;
                case ConsoleKey.NumPad9:
                    break;

                default:
                    break;
            }
            void Сastling(bool isLong)
            {
                int collum = isLong ? 0 : Board.Length - 1;
                int offset = isLong ? -1 : 1;
                Board[ToMove.Line, ToMove.Collum + offset] = Board[ToMove.Line, collum];
                BoardUpdate(ToMove.Line, ToMove.Collum + offset);
                
                Board[ToMove.Line, collum] = null;
                BoardUpdate(ToMove.Line, collum);

            }
        }
        private void WriteOnPosition((int Line, int Collum) position, string text) => WriteOnPosition(position.Line, position.Collum, text);
        private void WriteOnPosition(int line, int collum, string text)
        {
            Console.SetCursorPosition(collum, line);
            Console.Write(text);
            Console.ResetColor();
        }
        private bool IsCheck()
        {
            King king = _whiteToMove ? Board.WightKing : Board.BlackKing;

            if (AbleMovements.Contains((king.Position.Line, king.Position.Collum)))
            {
                king.IsUnderAttak = true;
                WriteOnPosition(4, 20, "\x1b[38:2:141:53:100m Check!!!");
                return true;
            }
            else
            {
                king.IsUnderAttak = false;
                WriteOnPosition(6, 20, " ".PadRight(10, ' '));
                return false;
            }
        }
    }
}
