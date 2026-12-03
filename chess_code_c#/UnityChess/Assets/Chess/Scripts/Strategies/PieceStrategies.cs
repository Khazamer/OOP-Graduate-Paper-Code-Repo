using System.Collections.Generic;
using OOADChess.Core;

// Java keeps one public class per file (enforced by javac). C# has no such rule;
// the six concrete strategies are grouped here because each is only a few lines.
// Split them into separate files if you want a 1:1 file mapping for the paper.

namespace OOADChess.Strategies
{
    // Java: strategy/KnightStrategy.java
    public class KnightStrategy : Strategy
    {
        public override List<string> PseudoLegalMoves(Board board, string startLocation, bool isWhite)
            => KnightMoves(startLocation);

        public override List<string> AttackedSquares(Board board, string startLocation, bool isWhite)
            => KnightMoves(startLocation);
    }

    // Java: strategy/BishopStrategy.java
    public class BishopStrategy : Strategy
    {
        public override List<string> PseudoLegalMoves(Board board, string startLocation, bool isWhite)
            => BishopMoves(board, startLocation);

        public override List<string> AttackedSquares(Board board, string startLocation, bool isWhite)
            => PseudoLegalMoves(board, startLocation, isWhite);
    }

    // Java: strategy/RookStrategy.java
    public class RookStrategy : Strategy
    {
        private bool moved = false;

        public override List<string> PseudoLegalMoves(Board board, string startLocation, bool isWhite)
            => RookMoves(board, startLocation);

        public override List<string> AttackedSquares(Board board, string startLocation, bool isWhite)
            => PseudoLegalMoves(board, startLocation, isWhite);

        public override bool IsRook() => true;

        public override void Move() { moved = true; }

        public override bool HasMoved() => moved;
    }

    // Java: strategy/QueenStrategy.java
    public class QueenStrategy : Strategy
    {
        public override List<string> PseudoLegalMoves(Board board, string startLocation, bool isWhite)
        {
            List<string> moves = RookMoves(board, startLocation);
            moves.AddRange(BishopMoves(board, startLocation));
            return moves;
        }

        public override List<string> AttackedSquares(Board board, string startLocation, bool isWhite)
            => PseudoLegalMoves(board, startLocation, isWhite);
    }

    // Java: strategy/KingStrategy.java
    public class KingStrategy : Strategy
    {
        private static readonly int[][] KingDirections =
        {
            new[] { 1, 1 }, new[] { 1, -1 }, new[] { -1, 1 }, new[] { -1, -1 },
            new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 }
        };

        private bool moved = false;

        public override List<string> PseudoLegalMoves(Board board, string startLocation, bool isWhite)
        {
            List<string> moves = SlidingMoves(board, startLocation, KingDirections, 1);
            if (!moved)
            {
                moves.Add("O-O");
                moves.Add("O-O-O");
            }
            return moves;
        }

        public override List<string> AttackedSquares(Board board, string startLocation, bool isWhite)
            => SlidingMoves(board, startLocation, KingDirections, 1);

        public override void Move() { moved = true; }

        public override bool HasMoved() => moved;

        public override bool IsKing() => true;
    }

    // Java: strategy/PawnStrategy.java
    public class PawnStrategy : Strategy
    {
        private bool moved = false;

        public override List<string> PseudoLegalMoves(Board board, string startLocation, bool isWhite)
        {
            var moves = new List<string>();
            if (isWhite)
            {
                if (!HasMoved())
                {
                    moves.AddRange(SlidingMoves(board, startLocation, new[] { new[] { 0, 1 } }, 2));
                }
                else
                {
                    moves.AddRange(SlidingMoves(board, startLocation, new[] { new[] { 0, 1 } }, 1));
                }
                string leftCapture = Offset(startLocation, -1, 1);
                string rightCapture = Offset(startLocation, 1, 1);
                if (Board.IsValidSquare(leftCapture) && board.PieceAt(leftCapture) != null)
                {
                    moves.Add(leftCapture);
                }
                if (Board.IsValidSquare(rightCapture) && board.PieceAt(rightCapture) != null)
                {
                    moves.Add(rightCapture);
                }
            }
            else
            {
                if (!HasMoved())
                {
                    moves.AddRange(SlidingMoves(board, startLocation, new[] { new[] { 0, -1 } }, 2));
                }
                else
                {
                    moves.AddRange(SlidingMoves(board, startLocation, new[] { new[] { 0, -1 } }, 1));
                }
                string leftCapture = Offset(startLocation, -1, -1);
                string rightCapture = Offset(startLocation, 1, -1);
                if (Board.IsValidSquare(leftCapture) && board.PieceAt(leftCapture) != null)
                {
                    moves.Add(leftCapture);
                }
                if (Board.IsValidSquare(rightCapture) && board.PieceAt(rightCapture) != null)
                {
                    moves.Add(rightCapture);
                }
            }
            return moves;
        }

        public override List<string> AttackedSquares(Board board, string startLocation, bool isWhite)
        {
            if (isWhite)
            {
                return SlidingMoves(board, startLocation, new[] { new[] { -1, 1 }, new[] { 1, 1 } }, 1);
            }
            return SlidingMoves(board, startLocation, new[] { new[] { -1, -1 }, new[] { 1, -1 } }, 1);
        }

        public override void Move() { moved = true; }

        public override bool HasMoved() => moved;

        public override bool IsPawn() => true;
    }
}
