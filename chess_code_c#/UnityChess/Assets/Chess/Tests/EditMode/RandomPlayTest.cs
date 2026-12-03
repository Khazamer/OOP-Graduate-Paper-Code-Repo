using System;
using System.Collections.Generic;
using NUnit.Framework;
using OOADChess.Core;

namespace OOADChess.Tests
{
    // Java: src/test/java/gameplay/RandomPlayTest.java
    //
    // Note: java.util.Random(42) and System.Random(42) use different algorithms,
    // so the two test suites play *different* random games from the same seed.
    // Both still check the same invariant.
    public class RandomPlayTest
    {
        [Test]
        public void FairPlayTest()
        {
            var random = new Random(42);

            for (int game = 0; game < 5; game++)
            {
                var board = new Board("default");
                int count = 0;

                while (count < 100 && !board.IsGameOver())
                {
                    List<Move> legalMoves = board.AllLegalMoves();
                    Assert.IsNotEmpty(legalMoves, "A live game must have a legal move");

                    Move move = legalMoves[random.Next(legalMoves.Count)];
                    Assert.IsTrue(board.Move(move.From, move.To),
                        "Selected move should still be legal: " + move);
                    count++;
                }

                Assert.LessOrEqual(count, 100);
            }
        }
    }
}
