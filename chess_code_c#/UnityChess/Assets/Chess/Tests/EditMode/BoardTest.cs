using NUnit.Framework;
using OOADChess.Core;
using OOADChess.Pieces;
using OOADChess.Strategies;

namespace OOADChess.Tests
{
    // Java: src/test/java/board/BoardTest.java (JUnit 5 -> NUnit via Unity Test Framework)
    //
    // Translation notes:
    //  * assertSame(obj, obj)    -> Assert.AreSame   (reference identity)
    //  * assertSame(2, intValue) -> Assert.AreEqual. The Java test only passes
    //    because Java caches boxed Integers in [-128, 127], so both boxes are the
    //    same object. In C# each boxing allocates a new object, so AreSame on
    //    ints would always fail.
    //  * assertTrue(x instanceof T) -> Assert.IsInstanceOf<T>(x)
    public class BoardTest
    {
        [Test]
        public void TestMoveKnightToValidSquare()
        {
            var board = new Board();
            var knight = new Piece(new KnightStrategy(), true);
            board.Place("a1", knight);

            board.Move("a1", "b3");

            Assert.IsNull(board.PieceAt(Board.SquareToCoordinates("a1")));
            Assert.AreSame(knight, board.PieceAt(Board.SquareToCoordinates("b3")));
        }

        [Test]
        public void TestInvalidKnightMoveLeavesPieceInPlace()
        {
            var board = new Board();
            var knight = new Piece(new KnightStrategy(), true);
            board.Place("a1", knight);

            board.Move("a1", "a2");

            Assert.AreSame(knight, board.PieceAt(Board.SquareToCoordinates("a1")));
            Assert.IsNull(board.PieceAt(Board.SquareToCoordinates("a2")));
        }

        [Test]
        public void TestMoveQueenToValidSquare()
        {
            var board = new Board();
            var queen = new Piece(new QueenStrategy(), true);
            board.Place("a1", queen);

            board.Move("a1", "a8");

            Assert.IsNull(board.PieceAt(Board.SquareToCoordinates("a1")));
            Assert.AreSame(queen, board.PieceAt(Board.SquareToCoordinates("a8")));
        }

        [Test]
        public void TestInvalidQueenMoveLeavesPieceInPlace()
        {
            var board = new Board();
            var queen = new Piece(new QueenStrategy(), true);
            board.Place("a1", queen);

            board.Move("a1", "b3");

            Assert.AreSame(queen, board.PieceAt(Board.SquareToCoordinates("a1")));
            Assert.IsNull(board.PieceAt(Board.SquareToCoordinates("b3")));
        }

        [Test]
        public void TestPromotion()
        {
            var board = new Board();
            var pawn = new Piece(new PawnStrategy(), true);
            board.Place("a1", new Piece(new KingStrategy(), true));
            board.Place("h8", new Piece(new KingStrategy(), false));
            board.Place("e7", pawn);

            Assert.IsTrue(board.Move("e7", "e8"));
            Assert.AreSame(pawn, board.PieceAt("e8"));
            Assert.IsInstanceOf<QueenStrategy>(pawn.Strategy);
        }

        [Test]
        public void TestKingsideCastle()
        {
            var board = new Board();
            var king = new Piece(new KingStrategy(), true);
            var rook = new Piece(new RookStrategy(), true);
            board.Place("e1", king);
            board.Place("h1", rook);
            board.Place("e8", new Piece(new KingStrategy(), false));

            Assert.IsTrue(board.Move("e1", "O-O"));
            Assert.AreSame(king, board.PieceAt("g1"));
            Assert.AreSame(rook, board.PieceAt("f1"));
            Assert.IsNull(board.PieceAt("e1"));
            Assert.IsNull(board.PieceAt("h1"));
        }

        [Test]
        public void TestQueensideCastle()
        {
            var board = new Board();
            var king = new Piece(new KingStrategy(), true);
            var rook = new Piece(new RookStrategy(), true);
            board.Place("e1", king);
            board.Place("a1", rook);
            board.Place("e8", new Piece(new KingStrategy(), false));

            Assert.IsTrue(board.Move("e1", "O-O-O"));
            Assert.AreSame(king, board.PieceAt("c1"));
            Assert.AreSame(rook, board.PieceAt("d1"));
            Assert.IsNull(board.PieceAt("e1"));
            Assert.IsNull(board.PieceAt("a1"));
        }

        [Test]
        public void TestBlackWin()
        {
            var board = new Board();
            var pieceFactory = new PieceFactory();
            Piece blackQueen1 = pieceFactory.CreateQueen(false);
            Piece blackQueen2 = pieceFactory.CreateQueen(false);
            Piece whiteKing = pieceFactory.CreateKing(true);
            board.Place("a1", blackQueen1);
            board.Place("a2", whiteKing);
            board.Place("a3", blackQueen2);
            Assert.IsTrue(board.IsGameOver());
            Assert.AreEqual(2, board.GetGameOver());
        }

        [Test]
        public void TestWhiteWin()
        {
            var board = new Board();
            var pieceFactory = new PieceFactory();
            Piece whiteQueen1 = pieceFactory.CreateQueen(true);
            Piece whiteQueen2 = pieceFactory.CreateQueen(true);
            Piece blackKing = pieceFactory.CreateKing(false);
            board.Place("a1", whiteQueen1);
            board.Place("a2", blackKing);
            board.Place("a8", whiteQueen2);
            board.Move("a8", "a3");
            Assert.IsTrue(board.IsGameOver());
            Assert.IsTrue(whiteQueen1.Strategy.HasMoved());
            Assert.IsFalse(whiteQueen1.Strategy.IsRook());
            Assert.AreEqual(1, board.GetGameOver());
        }

        [Test]
        public void TestStalemate()
        {
            var board = new Board();
            var pieceFactory = new PieceFactory();
            Piece blackQueen1 = pieceFactory.CreateQueen(false);
            Piece blackQueen2 = pieceFactory.CreateQueen(false);
            Piece blackQueen3 = pieceFactory.CreateQueen(false);
            Piece whiteKing = pieceFactory.CreateKing(true);
            board.Place("c4", blackQueen1);
            board.Place("e4", blackQueen2);
            board.Place("a1", blackQueen3);
            board.Place("d2", whiteKing);
            Assert.IsTrue(board.IsGameOver());
            Assert.AreEqual(3, board.GetGameOver());
        }
    }
}
