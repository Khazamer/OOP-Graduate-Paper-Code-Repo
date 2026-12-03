using System;
using System.Collections.Generic;
using System.Linq;
using OOADChess.Observers;
using OOADChess.Pieces;

namespace OOADChess.Core
{
    // Java: board/Board.java
    //
    // Namespace note: Java has package `board` + class `Board`. C# guidelines
    // advise against a namespace and a type sharing a name (it causes lookup
    // ambiguity), so packages map to OOADChess.Core / .Pieces / .Strategies /
    // .Observers / .Gameplay.
    // Java: `public record Move(String from, String to) {}` nested inside Board.
    // Two C# differences force changes here:
    //  * C# 9 records need an IsExternalInit shim in Unity, so this is a readonly struct.
    //  * C# uses PascalCase for both types and methods, so a nested type `Move`
    //    would clash with the method `Board.Move(...)` (error CS0102). Java avoids
    //    the clash only because its method is lowercase `move`. The struct
    //    therefore lives at namespace level.
    public readonly struct Move
    {
        public Move(string from, string to) { From = from; To = to; }
        public string From { get; }
        public string To { get; }
        public override string ToString() => $"Move[from={From}, to={To}]";
    }

    public class Board
    {
        private readonly List<List<Piece>> board = new List<List<Piece>>();
        public const int BoardSize = 8;
        private bool whiteTurn = true;
        public int gameOver = 0;
        public Context.Builder turnBuilder;

        // Not in the Java class: exposes whose turn it is so the Unity controller
        // can decide whether a click selects a piece. (Java's console loop never
        // needed this because the user typed both squares at once.)
        public bool WhiteTurn => whiteTurn;

        public Board()
        {
            for (int col = 0; col < BoardSize; col++)
            {
                var file = new List<Piece>();
                for (int row = 0; row < BoardSize; row++) file.Add(null);
                board.Add(file);
            }
        }

        public Board(string type) : this() // Initializes the 8x8 empty grid first!
        {
            var pieceFactory = new PieceFactory();

            if (string.Equals("default", type, StringComparison.OrdinalIgnoreCase))
            {
                // --- WHITE PIECES (Ranks 1 and 2) ---
                Place("a1", pieceFactory.CreateRook(true));
                Place("b1", pieceFactory.CreateKnight(true));
                Place("c1", pieceFactory.CreateBishop(true));
                Place("d1", pieceFactory.CreateQueen(true));
                Place("e1", pieceFactory.CreateKing(true));
                Place("f1", pieceFactory.CreateBishop(true));
                Place("g1", pieceFactory.CreateKnight(true));
                Place("h1", pieceFactory.CreateRook(true));

                for (char file = 'a'; file <= 'h'; file++)
                {
                    Place(file + "2", pieceFactory.CreatePawn(true));
                }

                // --- BLACK PIECES (Ranks 7 and 8) ---
                for (char file = 'a'; file <= 'h'; file++)
                {
                    Place(file + "7", pieceFactory.CreatePawn(false));
                }

                Place("a8", pieceFactory.CreateRook(false));
                Place("b8", pieceFactory.CreateKnight(false));
                Place("c8", pieceFactory.CreateBishop(false));
                Place("d8", pieceFactory.CreateQueen(false));
                Place("e8", pieceFactory.CreateKing(false));
                Place("f8", pieceFactory.CreateBishop(false));
                Place("g8", pieceFactory.CreateKnight(false));
                Place("h8", pieceFactory.CreateRook(false));
            }
        }

        public int GetGameOver() => gameOver;

        // Java returns List.of(col, row) as a stand-in tuple; C# has value tuples.
        public static (int Col, int Row) SquareToCoordinates(string location)
        {
            if (!IsValidSquare(location))
            {
                throw new ArgumentException("Invalid square: " + location);
            }
            int col = location[0] - 'a';
            int row = location[1] - '1';
            return (col, row);
        }

        public static string CoordinatesToSquare(int col, int row)
        {
            return $"{(char)('a' + col)}{(char)('1' + row)}";
        }

        public static bool IsValidSquare(string location)
        {
            return location != null && location.Length == 2 &&
                   location[0] >= 'a' && location[0] <= 'h' &&
                   location[1] >= '1' && location[1] <= '8';
        }

        public Piece PieceAt((int Col, int Row) location) => board[location.Col][location.Row];

        public Piece PieceAt(int col, int row) => board[col][row];

        public Piece PieceAt(string square)
        {
            if (!IsValidSquare(square))
            {
                return null;
            }
            return PieceAt(SquareToCoordinates(square));
        }

        public void Place(string square, Piece piece)
        {
            var coordinates = SquareToCoordinates(square);
            board[coordinates.Col][coordinates.Row] = piece;
        }

        public List<string> LegalMoves(string startLocation)
        {
            if (!IsValidSquare(startLocation))
            {
                return null;
            }
            Piece piece = PieceAt(startLocation);
            if (piece == null || piece.IsWhite != whiteTurn)
            {
                return null;
            }

            // Java streams -> LINQ
            return piece.Strategy
                .PseudoLegalMoves(this, startLocation, piece.IsWhite)
                .Where(to => IsLegalMove(startLocation, to))
                .ToList();
        }

        public bool IsLegalMove(string startLocation, string endLocation)
        {
            if (!IsValidSquare(startLocation) || endLocation == null)
            {
                return false;
            }

            Piece moving = PieceAt(startLocation);
            if (moving == null || moving.IsWhite != whiteTurn)
            {
                return false;
            }

            bool kingSideCastle = endLocation == "O-O";
            bool queenSideCastle = endLocation == "O-O-O";
            bool castling = moving.Strategy.IsKing() && (kingSideCastle || queenSideCastle);
            if (castling)
            {
                string destination = ResolveKingMove(startLocation, endLocation);
                return moving.Strategy.PseudoLegalMoves(this, startLocation, moving.IsWhite)
                           .Contains(endLocation)
                       && CanCastle(startLocation, destination, moving.IsWhite);
            }

            if (!IsValidSquare(endLocation) || startLocation == endLocation)
            {
                return false;
            }

            Piece target = PieceAt(endLocation);
            if (target != null && (target.IsWhite == moving.IsWhite || target.Strategy.IsKing()))
            {
                // checkmate logic should be handled elsewhere
                return false;
            }

            if (!moving.Strategy
                    .PseudoLegalMoves(this, startLocation, moving.IsWhite)
                    .Contains(endLocation))
            {
                return false;
            }

            return LeavesKingSafe(startLocation, endLocation, moving.IsWhite);
        }

        public bool IsInCheck(bool whiteSide)
        {
            string kingSquare = FindKing(whiteSide);

            return kingSquare != null && IsSquareAttacked(kingSquare, !whiteSide);
        }

        private string ResolveKingMove(string from, string to)
        {
            Piece piece = PieceAt(from);
            if (piece == null || !piece.Strategy.IsKing()) return to;

            return to switch
            {
                "O-O" => "g" + from[1],
                "O-O-O" => "c" + from[1],
                _ => to
            };
        }

        private bool CanCastle(string from, string to, bool side)
        {
            int homeRank = side ? 1 : 8; // white king is at e1 and black king is at e8.
            if (from != "e" + homeRank ||
                !(to == "g" + homeRank || to == "c" + homeRank))
            {
                return false;
            }

            Piece king = PieceAt(from); // Checking that the king conditions work for castling
            if (king == null || !king.Strategy.IsKing() || king.IsWhite != side
                || king.Strategy.HasMoved() || IsInCheck(side))
            {
                return false;
            }

            bool kingSide = to[0] == 'g'; // castling to g requires the h rook.
            string rookSquare = (kingSide ? "h" : "a") + homeRank; // otherwise it's using the "a" rook
            Piece rook = PieceAt(rookSquare);

            if (rook == null || rook.IsWhite != side
                || !rook.Strategy.IsRook()
                || rook.Strategy.HasMoved())
            {
                return false;
            }

            string[] squares = kingSide
                ? new[] { "f" + homeRank, "g" + homeRank }
                : new[] { "d" + homeRank, "c" + homeRank, "b" + homeRank };
            foreach (string square in squares)
            {
                if (PieceAt(square) != null)
                {
                    return false;
                }
            }

            string transit = (kingSide ? "f" : "d") + homeRank;
            return !IsSquareAttacked(transit, !side)
                   && !IsSquareAttacked(to, !side);
        }

        public bool IsSquareAttacked(string square, bool byWhite)
        {
            if (!IsValidSquare(square))
            {
                return false;
            }
            for (int col = 0; col < BoardSize; col++)
            {
                for (int row = 0; row < BoardSize; row++)
                {
                    Piece piece = PieceAt(col, row);
                    if (piece == null || piece.IsWhite != byWhite)
                    {
                        continue;
                    }
                    string from = CoordinatesToSquare(col, row);
                    if (piece.Strategy.AttackedSquares(this, from, byWhite).Contains(square))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private string FindKing(bool whiteSide)
        {
            for (int col = 0; col < BoardSize; col++)
            {
                for (int row = 0; row < BoardSize; row++)
                {
                    Piece piece = PieceAt(col, row);
                    if (piece != null && piece.IsWhite == whiteSide && piece.Strategy.IsKing())
                    {
                        return CoordinatesToSquare(col, row);
                    }
                }
            }
            return null;
        }

        private bool LeavesKingSafe(string from, string to, bool side)
        {
            Piece moving = PieceAt(from);
            Piece captured = PieceAt(to);
            Place(from, null);
            Place(to, moving);
            try
            {
                return !IsInCheck(side);
            }
            finally
            {
                Place(from, moving);
                Place(to, captured);
            }
        }

        public bool Move(string startLocation, string endLocation)
        {
            turnBuilder = new Context.Builder();
            if (!IsLegalMove(startLocation, endLocation))
            {
                return false;
            }
            Piece moving = PieceAt(startLocation);
            bool kingSideCastle = moving.Strategy.IsKing() && endLocation == "O-O";
            bool queenSideCastle = moving.Strategy.IsKing() && endLocation == "O-O-O";
            string destination = (kingSideCastle || queenSideCastle)
                ? ResolveKingMove(startLocation, endLocation)
                : endLocation;

            Piece captured = PieceAt(destination);
            moving.Move();
            Place(startLocation, null);
            Place(destination, moving);
            if (captured != null) turnBuilder.IsCapture(true);
            Promote(moving, destination);
            turnBuilder = turnBuilder.IsCheck(IsInCheck(!whiteTurn));
            turnBuilder = turnBuilder.StartLocation(startLocation);
            turnBuilder = turnBuilder.EndLocation(destination);

            if (kingSideCastle || queenSideCastle)
            {
                int homeRank = moving.IsWhite ? 1 : 8;
                string rookFrom = (kingSideCastle ? "h" : "a") + homeRank;
                string rookTo = (kingSideCastle ? "f" : "d") + homeRank;
                Piece rook = PieceAt(rookFrom);
                rook.Move();
                Place(rookFrom, null);
                Place(rookTo, rook);
                turnBuilder.IsCastle(true);
            }

            whiteTurn = !whiteTurn;
            Context turnContext = turnBuilder.Build();
            EventBus.GetBus().UpdateObservers(turnContext);
            return true;
        }

        public void Promote(Piece piece, string endLocation)
        {
            if (piece.Strategy.IsPawn())
            {
                if (whiteTurn && endLocation.EndsWith("8"))
                {
                    piece.Promote();
                    turnBuilder = turnBuilder.IsPromote(true);
                }
                else if (!whiteTurn && endLocation.EndsWith("1"))
                {
                    piece.Promote();
                    turnBuilder = turnBuilder.IsPromote(true);
                }
            }
        }

        public bool IsGameOver()
        {
            if (!HasLegalMoves())
            {
                if (IsInCheck(whiteTurn))
                {
                    gameOver = whiteTurn
                        ? 2  // black won
                        : 1; // white won
                }
                else
                {
                    gameOver = 3; // stalemate
                }
                return true;
            }
            return false;
        }

        public bool HasLegalMoves() => AllLegalMoves().Count > 0;

        public List<Move> AllLegalMoves()
        {
            var legalMoves = new List<Move>();
            for (int col = 0; col < BoardSize; col++)
            {
                for (int row = 0; row < BoardSize; row++)
                {
                    Piece piece = PieceAt(col, row);
                    if (piece != null && piece.IsWhite == whiteTurn)
                    {
                        string startLocation = CoordinatesToSquare(col, row);
                        foreach (string destination in LegalMoves(startLocation))
                        {
                            legalMoves.Add(new Move(startLocation, destination));
                        }
                    }
                }
            }
            return legalMoves;
        }
    }
}
