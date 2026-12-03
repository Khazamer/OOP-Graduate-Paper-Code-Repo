using OOADChess.Strategies;

namespace OOADChess.Pieces
{
    // Java: piece/Piece.java
    // Java getters (getSide(), getStrategy()) become C# properties.
    public class Piece
    {
        public Piece(Strategy strategy, bool isWhite)
        {
            IsWhite = isWhite;
            Strategy = strategy;
        }

        // Java: getSide()
        public bool IsWhite { get; }

        // Java: getStrategy(). Private setter because promotion swaps it at runtime.
        public Strategy Strategy { get; private set; }

        public void Move() => Strategy.Move();

        public void Promote() => Strategy = new QueenStrategy();
    }
}
