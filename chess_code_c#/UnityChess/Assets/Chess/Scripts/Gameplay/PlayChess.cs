using System;
using OOADChess.Core;

namespace OOADChess.Gameplay
{
    // Java: gameplay/PlayChess.java
    //
    // The largest structural change in the port. Java's play() is a blocking
    //     while (true) { if (isGameOver()) break; selectMove(); move(); }
    // loop that waits on Scanner(System.in). Unity owns the main loop and calls
    // Update() once per frame; blocking there freezes the editor. So the loop is
    // inverted: input arrives as events (SubmitMove), and the "loop condition"
    // (IsGameOver) is checked after each move instead of before each prompt.
    //
    // This class stays plain C# (no UnityEngine reference) so it can be unit
    // tested in Edit Mode. Logging is injected instead of calling Debug.Log.
    public class PlayChess
    {
        public Board gameBoard;
        private readonly Action<string> log;

        public bool Finished { get; private set; }

        public PlayChess(Board board, Action<string> log = null)
        {
            gameBoard = board;
            this.log = log ?? (_ => { });
        }

        // Replaces one iteration of Java's play() loop + selectMove().
        // Returns false (and logs, as Java did) if the move is not legal.
        public bool SubmitMove(string startingSquare, string endingSquare)
        {
            if (Finished) return false;

            if (!gameBoard.IsLegalMove(startingSquare, endingSquare))
            {
                log("Invalid input. Enter two coordinates separated by a space (e.g., e2 e4).");
                return false;
            }

            gameBoard.Move(startingSquare, endingSquare);
            CheckGameOver();
            return true;
        }

        // Java's selectMove() parsed "e2 e4" from the console. Kept so text input
        // (or a test) can drive the game exactly the way the Java version did.
        public bool SubmitTextMove(string input)
        {
            string[] parts = (input ?? "").Trim().Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2)
            {
                log("Invalid input. Enter two coordinates separated by a space (e.g., e2 e4).");
                return false;
            }
            return SubmitMove(parts[0], parts[1]);
        }

        // The tail of Java's play(): runs once when the loop would have exited.
        public bool CheckGameOver()
        {
            if (Finished) return true;
            if (!gameBoard.IsGameOver()) return false;

            Finished = true;
            log("Game Over! " + ResultMessage());
            return true;
        }

        public string ResultMessage()
        {
            int winner = gameBoard.GetGameOver();
            if (winner == 1) return "White won!";
            if (winner == 2) return "Black won!";
            return "Stalemate!";
        }
    }
}
