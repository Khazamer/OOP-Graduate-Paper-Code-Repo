using OOADChess.Core;
using OOADChess.Observers;
using UnityEngine;

namespace OOADChess.Gameplay
{
    // Java: gameplay/ChessGameLauncher.java (main) + the input half of PlayChess.
    //
    // Java's entry point is `public static void main`. Unity has no main(): the
    // engine creates objects from a scene and calls lifecycle hooks (Awake, Start,
    // Update, OnGUI, OnDestroy). The Bootstrap() method below uses
    // [RuntimeInitializeOnLoadMethod] so pressing Play in any scene (even an empty
    // one) creates this object, which then wires things up in Start() exactly
    // like Java's main() did: display -> subscribe to bus -> board -> game.
    public class ChessGameLauncher : MonoBehaviour
    {
        [Tooltip("Shows a text box that accepts moves in the Java console format, e.g. 'e2 e4' or 'e1 O-O'.")]
        [SerializeField] private bool showTextInput = true;

        private ChessBoardView display;
        private Board board;
        private PlayChess game;
        private Camera cam;

        private string selectedSquare;
        private string textInput = "";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
#if UNITY_2023_1_OR_NEWER
            bool exists = FindFirstObjectByType<ChessGameLauncher>() != null;
#else
            bool exists = FindObjectOfType<ChessGameLauncher>() != null;
#endif
            if (!exists) new GameObject("ChessGame").AddComponent<ChessGameLauncher>();
        }

        private void Start()
        {
            SetUpCamera();

            // Setup display
            display = new GameObject("ChessBoardDisplay").AddComponent<ChessBoardView>();
            EventBus.GetBus().AddObserver(display);

            // Setup actual board
            board = new Board("default"); // made this default board maker for ease of use
            game = new PlayChess(board, Debug.Log);

            // Java calls game.play() here and blocks. In Unity, Update() is the loop.
        }

        private void Update()
        {
            if (game.Finished) return;
            if (!TryGetClick(out Vector2 screenPos)) return;

            Vector3 world = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -cam.transform.position.z));
            if (!display.TryGetSquareAt(world, out string square))
            {
                ClearSelection();
                return;
            }
            HandleSquareClick(square);
        }

        // Two clicks replace Java's single line "e2 e4".
        private void HandleSquareClick(string square)
        {
            var clicked = board.PieceAt(square);
            bool ownPiece = clicked != null && clicked.IsWhite == board.WhiteTurn;

            if (selectedSquare == null || (ownPiece && square != selectedSquare))
            {
                if (!ownPiece) return;
                selectedSquare = square;
                display.ShowSelection(square, board.LegalMoves(square));
                return;
            }

            string from = selectedSquare;
            string to = MapCastleClick(from, square);
            ClearSelection();
            if (from == square) return;

            if (game.SubmitMove(from, to)) AfterMove();
        }

        private void AfterMove()
        {
            if (game.Finished) display.SetStatus("Game Over! " + game.ResultMessage());
        }

        // Java users typed "e1 O-O". With a mouse, clicking the king then g1/c1
        // is mapped to the same strings so Board's castling API is unchanged.
        private string MapCastleClick(string from, string to)
        {
            var piece = board.PieceAt(from);
            if (piece == null || !piece.Strategy.IsKing() || from[0] != 'e' || to[1] != from[1]) return to;
            if (to[0] == 'g') return "O-O";
            if (to[0] == 'c') return "O-O-O";
            return to;
        }

        private void ClearSelection()
        {
            selectedSquare = null;
            display.ShowSelection(null, null);
        }

        // Works with either the legacy Input Manager or the new Input System package,
        // whichever the project has enabled (Project Settings > Player > Active Input Handling).
        private static bool TryGetClick(out Vector2 screenPos)
        {
#if ENABLE_INPUT_SYSTEM
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                screenPos = mouse.position.ReadValue();
                return true;
            }
#else
            if (Input.GetMouseButtonDown(0))
            {
                screenPos = Input.mousePosition;
                return true;
            }
#endif
            screenPos = default;
            return false;
        }

        // Optional console-style input that mirrors PlayChess.selectMove() in Java.
        private void OnGUI()
        {
            if (!showTextInput || game == null || game.Finished) return;

            GUILayout.BeginArea(new Rect(10, 10, 260, 60));
            GUILayout.Label("Move (e.g. e2 e4, e1 O-O):");
            GUILayout.BeginHorizontal();
            textInput = GUILayout.TextField(textInput, GUILayout.Width(150));
            bool enter = Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Return;
            if (GUILayout.Button("Move") || enter)
            {
                ClearSelection();
                if (game.SubmitTextMove(textInput)) AfterMove();
                textInput = "";
            }
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void SetUpCamera()
        {
            cam = Camera.main;
            if (cam == null)
            {
                cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
            }
            cam.orthographic = true;
            cam.orthographicSize = 5.4f;
            cam.transform.position = new Vector3(0f, -0.3f, -10f);
            cam.transform.rotation = Quaternion.identity;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.17f, 0.17f, 0.19f);
        }
    }
}
