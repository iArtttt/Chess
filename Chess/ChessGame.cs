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


            WriteOnPosition(3, 20, _whiteToMove ? "White turn" : "Black turn");

            do
            {
                Update();
                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.Escape)
                {
                    isEnd = true;
                    break;
                }
                MoveCursor(key);
                isEnd = GameIsFinished();

            } while (!isEnd);
            
        }

        private bool GameIsFinished()
        {
            bool isEnd = false;

            if (IsCheckmate())
            {
                isEnd = true;
                string wictoryMessage = (!_whiteToMove ? "White" : "Black") + " WIN!!!"; 
                Writer.WriteOnPosition(6, 20, wictoryMessage);
            }
            else if (IsStalemate())
            {
                isEnd = true;
                Writer.WriteOnPosition(6, 20, "Drow");
            }

            return isEnd;
        }
        private void Update()
        {
            if (ToMove == (-1, -1))
            {
                Board.BoardUpdate(PrevCursorPosition, PrintAbleMoves);
                Board.BoardUpdate(CursorPosition, ConsoleColor.Cyan, ConsoleColor.DarkCyan, PrintAbleMoves);
            }
            else
            {
                Board.BoardUpdate(PrevCursorPosition, PrintAbleMoves);
                PrintAbleMoves(ToMove);
                Board.BoardUpdate(CursorPosition, ConsoleColor.Cyan, ConsoleColor.DarkCyan, PrintAbleMoves);
            }
        }
        private void PrintAbleMoves((int Line, int Collum) position, bool toClear = false) => PrintAbleMoves(position.Line, position.Collum, toClear);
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
                            Board.BoardUpdate(lineToCheck, collum, ConsoleColor.Yellow, ConsoleColor.DarkYellow, PrintAbleMoves, toClear);
                            if (_movementsToFeel) AbleMovements.Add((lineToCheck, collum));
                        }
                        else
                            break;
                    }
                    goto case PiecesAbleMoves.OneStep;

                case PiecesAbleMoves.OneStep:

                    if (IsInBoard(line + step, collum) && Board[line + step, collum] == null)
                    {
                        Board.BoardUpdate(line + step, collum, ConsoleColor.Yellow, ConsoleColor.DarkYellow, PrintAbleMoves, toClear);
                        if (_movementsToFeel) AbleMovements.Add((line + step, collum));
                    }
                    for (int i = -1; i < 2; i += 2)
                    {
                        if (IsInBoard(line + step, collum + i) && Board[line + step, collum + i] != null
                            && isBlack != Board[line + step, collum + i]!.Icon.HasFlag(PiececeType.Black))
                        {
                            Board.BoardUpdate(line + step, collum + i, ConsoleColor.Red, ConsoleColor.DarkRed, PrintAbleMoves, toClear);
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
                    Board.BoardUpdate(line, collum, ConsoleColor.Yellow, ConsoleColor.DarkYellow, PrintAbleMoves, toClear);
                    if (_movementsToFeel) AbleMovements.Add((line, collum));
                    return true;
                }
                if (isBlack == !piece.Icon.HasFlag(PiececeType.Black))
                {
                    Board.BoardUpdate(line, collum, ConsoleColor.Red, ConsoleColor.DarkRed, PrintAbleMoves, toClear);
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
                            
                        PrintAbleMoves(CursorPosition, true);
                        PrintAbleMoves(ToMove, true);

                        Piece piece = Board[ToMove]!;
                        Board[CursorPosition] = piece;
                        Board[ToMove] = null;
                        Board.BoardUpdate(ToMove);

                        if (piece is King king && king.MovesCounter == 0)
                        {
                            if (CursorPosition.Collum == ToMove.Collum + 2) Сastling(false);
                            else if (CursorPosition.Collum == ToMove.Collum - 2) Сastling(true);
                                
                        }
                        piece.Move();

                        bool movedPieceIsBlack = piece.Icon.HasFlag(PiececeType.Black);
                        PromotePawn(CursorPosition.Line, CursorPosition.Collum, movedPieceIsBlack);

                        WriteOnPosition(10, 0, " ".PadRight(20));
                        _whiteToMove = !_whiteToMove;
                        IsCheck();

                        ToMove = (-1, -1);
                        AbleMovements.Clear();
                        _isSelected = !_isSelected;

                        WriteOnPosition(3, 20, _whiteToMove ? "White turn" : "Black turn");
                    }
                    else if (Board[CursorPosition] != null 
                        && (Board[CursorPosition]!.Icon.HasFlag(PiececeType.Black) != _whiteToMove))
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

                case ConsoleKey.W: goto case ConsoleKey.UpArrow;
                case ConsoleKey.A: goto case ConsoleKey.LeftArrow;
                case ConsoleKey.S: goto case ConsoleKey.DownArrow;
                case ConsoleKey.D: goto case ConsoleKey.RightArrow;

                case ConsoleKey.H:
                    break;

                case ConsoleKey.Spacebar:
                    goto case ConsoleKey.Enter;

                case ConsoleKey.NumPad0: goto case ConsoleKey.Enter;
                case ConsoleKey.NumPad1:
                    break;
                case ConsoleKey.NumPad2: goto case ConsoleKey.DownArrow;
                case ConsoleKey.NumPad3:
                    break;
                case ConsoleKey.NumPad4: goto case ConsoleKey.LeftArrow;
                case ConsoleKey.NumPad5:
                    break;
                case ConsoleKey.NumPad6: goto case ConsoleKey.RightArrow;
                case ConsoleKey.NumPad7:
                    break;
                case ConsoleKey.NumPad8: goto case ConsoleKey.UpArrow;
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
                Board.BoardUpdate(ToMove.Line, ToMove.Collum + offset);
                
                Board[ToMove.Line, collum] = null;
                Board.BoardUpdate(ToMove.Line, collum);

            }
        }
        private void WriteOnPosition(int line, int collum, string text)
        {
            Console.SetCursorPosition(collum, line);
            Console.Write(text);
            Console.ResetColor();
        }
        private void PromotePawn(int line, int collum, bool isBlack)
        {
            var piece = Board[line, collum];
            if (piece == null) return;

            if (piece is not Pawn) return;

            int promotionLine = isBlack ? Board.Length - 1 : 0;
            if (line != promotionLine) return;

            WriteOnPosition(12, 20, "Pawn Promotion! Press:");
            WriteOnPosition(13, 20, "Q - Queen (Ферзь)");
            WriteOnPosition(14, 20, "R - Rook  (Ладья)");
            WriteOnPosition(15, 20, "B - Bishop (Слон)");
            WriteOnPosition(16, 20, "N - Knight (Конь)");

            Piece? newPiece = null;
            bool validChoice = false;

            while (!validChoice)
            {
                ConsoleKey choice = Console.ReadKey(true).Key;
                switch (choice)
                {
                    case ConsoleKey.Q:
                        newPiece = new Queen(isBlack);
                        validChoice = true;
                        break;
                    case ConsoleKey.R:
                        newPiece = new Rook(isBlack);
                        validChoice = true;
                        break;
                    case ConsoleKey.B:
                        newPiece = new Bishop(isBlack);
                        validChoice = true;
                        break;
                    case ConsoleKey.N:
                        newPiece = new Knite(isBlack);
                        validChoice = true;
                        break;
                }
            }

            if (newPiece != null)
            {
                Board[line, collum] = newPiece;
                Board.BoardUpdate(line, collum);
            }

            for (int i = 12; i <= 16; i++)
            {
                WriteOnPosition(i, 20, " ".PadRight(30));
            }
        }

        private bool IsCheck()
        {
            King king = _whiteToMove ? Board.WightKing : Board.BlackKing;

            return IsKingUnderAttack(king);
        }

        private bool IsKingUnderAttack(King king)
        {
            var originalAbleMovements = new HashSet<(int Line, int Collum)>(AbleMovements);
            AbleMovements.Clear();

            _movementsToFeel = true;
            bool attackerIsBlack = _whiteToMove;

            for (int line = 0; line < Board.Length; line++)
            {
                for (int collum = 0; collum < Board.Length; collum++)
                {
                    var piece = Board[line, collum];
                    if (piece != null && piece.Icon.HasFlag(PiececeType.Black) == attackerIsBlack)
                    {
                        PrintAbleMoves(line, collum, toClear: true);
                    }
                }
            }

            bool isCheck = AbleMovements.Contains((king.Position.Line, king.Position.Collum));

            _movementsToFeel = false;
            AbleMovements = originalAbleMovements;

            return isCheck;
        }
        private bool IsCheckmate()
        {
            King defenderKing = _whiteToMove ? Board.WightKing : Board.BlackKing;

            if (!IsKingUnderAttack(defenderKing)) return false;

            bool defenderIsBlack = !_whiteToMove;

            for (int l = 0; l < Board.Length; l++)
            {
                for (int c = 0; c < Board.Length; c++)
                {
                    var piece = Board[l, c];
                    if (piece != null && piece.Icon.HasFlag(PiececeType.Black) == defenderIsBlack)
                    {
                        var originalAbleMovements = new HashSet<(int Line, int Collum)>(AbleMovements);
                        AbleMovements.Clear();

                        _movementsToFeel = true;
                        PrintAbleMoves(l, c, toClear: true);
                        var movesToTest = new HashSet<(int Line, int Collum)>(AbleMovements);

                        _movementsToFeel = false;
                        AbleMovements = originalAbleMovements;

                        foreach (var move in movesToTest)
                        {

                            Piece? originalTargetPiece = Board[move.Line, move.Collum];
                            (int Line, int Collum) originalKingPos = defenderKing.Position;

                            Board[move.Line, move.Collum] = piece;
                            Board[l, c] = null;

                            if (piece is King) defenderKing.Position = move;

                            bool stillCheck = IsKingUnderAttack(defenderKing);

                            Board[l, c] = piece;
                            Board[move.Line, move.Collum] = originalTargetPiece;
                            if (piece is King) defenderKing.Position = originalKingPos;

                            if (!stillCheck) return false;
                        }
                    }
                }
            }
            return true;
        }
        private bool IsStalemate()
        {
            King defenderKing = _whiteToMove ? Board.WightKing : Board.BlackKing;

            if (IsKingUnderAttack(defenderKing)) return false;

            bool defenderIsBlack = !_whiteToMove;

            for (int l = 0; l < Board.Length; l++)
            {
                for (int c = 0; c < Board.Length; c++)
                {
                    var piece = Board[l, c];
                    if (piece != null && piece.Icon.HasFlag(PiececeType.Black) == defenderIsBlack)
                    {
                        var originalAbleMovements = new HashSet<(int Line, int Collum)>(AbleMovements);
                        AbleMovements.Clear();

                        _movementsToFeel = true;
                        PrintAbleMoves(l, c, toClear: true);
                        var movesToTest = new HashSet<(int Line, int Collum)>(AbleMovements);

                        _movementsToFeel = false;
                        AbleMovements = originalAbleMovements;

                        foreach (var move in movesToTest)
                        {
                            Piece? originalTargetPiece = Board[move.Line, move.Collum];
                            (int Line, int Collum) originalKingPos = defenderKing.Position;

                            Board[move.Line, move.Collum] = piece;
                            Board[l, c] = null;
                            if (piece is King) defenderKing.Position = move;

                            bool selfCheck = IsKingUnderAttack(defenderKing);

                            Board[l, c] = piece;
                            Board[move.Line, move.Collum] = originalTargetPiece;
                            if (piece is King) defenderKing.Position = originalKingPos;

                            if (!selfCheck) return false;
                        }
                    }
                }
            }
            return true;
        }

    }
}
