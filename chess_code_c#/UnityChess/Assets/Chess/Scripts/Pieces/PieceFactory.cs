using OOADChess.Strategies;

namespace OOADChess.Pieces
{
    // Java: piece/PieceFactory.java
    public class PieceFactory
    {
        public Piece CreatePawn(bool isWhite) => new Piece(new PawnStrategy(), isWhite);

        public Piece CreateKnight(bool isWhite) => new Piece(new KnightStrategy(), isWhite);

        public Piece CreateBishop(bool isWhite) => new Piece(new BishopStrategy(), isWhite);

        public Piece CreateRook(bool isWhite) => new Piece(new RookStrategy(), isWhite);

        public Piece CreateQueen(bool isWhite) => new Piece(new QueenStrategy(), isWhite);

        public Piece CreateKing(bool isWhite) => new Piece(new KingStrategy(), isWhite);
    }
}
