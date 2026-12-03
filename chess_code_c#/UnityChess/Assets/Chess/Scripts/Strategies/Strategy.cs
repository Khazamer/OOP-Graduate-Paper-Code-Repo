using System.Collections.Generic;
using OOADChess.Core;

namespace OOADChess.Strategies
{
    // Java: strategy/Strategy.java
    //
    // C# note: methods are non-virtual by default, so every method a subclass
    // replaces must be marked `virtual` here and `override` there. In Java every
    // instance method is implicitly virtual (e.g. PawnStrategy.move() overrides
    // without @Override).
    public abstract class Strategy
    {
        private static readonly int[][] KnightOffsets =
        {
            new[] { 2, 1 }, new[] { 2, -1 }, new[] { -2, 1 }, new[] { -2, -1 },
            new[] { 1, 2 }, new[] { 1, -2 }, new[] { -1, 2 }, new[] { -1, -2 }
        };

        public virtual void Move() { }

        public virtual bool HasMoved() => true;

        // Returns potential squares without considering how it affects the board (so things like checks)
        public abstract List<string> PseudoLegalMoves(Board board, string startLocation, bool isWhite);

        // Returns squares attacked by this piece, mostly relevant for something like a pawn that attacks places it doesn't move
        public abstract List<string> AttackedSquares(Board board, string startLocation, bool isWhite);

        public static string Offset(string startLocation, int colOffset, int rowOffset)
        {
            char file = (char)(startLocation[0] + colOffset);
            char rank = (char)(startLocation[1] + rowOffset);
            return $"{file}{rank}";
        }

        protected List<string> RookMoves(Board board, string start)
        {
            return SlidingMoves(board, start, new[]
            {
                new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 }
            }, Board.BoardSize - 1);
        }

        protected List<string> BishopMoves(Board board, string start)
        {
            return SlidingMoves(board, start, new[]
            {
                new[] { 1, 1 }, new[] { 1, -1 }, new[] { -1, 1 }, new[] { -1, -1 }
            }, Board.BoardSize - 1);
        }

        protected List<string> SlidingMoves(Board board, string start, int[][] directions, int maxDistance)
        {
            var moves = new List<string>();
            foreach (int[] direction in directions)
            {
                for (int distance = 1; distance <= maxDistance; distance++)
                {
                    string square = Offset(start, direction[0] * distance, direction[1] * distance);
                    if (!Board.IsValidSquare(square)) break;
                    moves.Add(square);
                    if (board.PieceAt(square) != null) break;
                }
            }
            return moves;
        }

        protected List<string> KnightMoves(string start)
        {
            var moves = new List<string>();
            foreach (int[] offset in KnightOffsets)
            {
                string square = Offset(start, offset[0], offset[1]);
                if (Board.IsValidSquare(square))
                {
                    moves.Add(square);
                }
            }
            return moves;
        }

        public virtual bool IsPawn() => false;
        public virtual bool IsRook() => false;
        public virtual bool IsKing() => false;
    }
}
