using System.Collections.Generic;
using UnityEngine;

namespace OOADChess.Observers
{
    // Java: observers/ChessBoardDisplay.java (Swing JFrame + 64 JLabels).
    //
    // Same design as the Java display: it is a pure observer. It never reads the
    // Board; it keeps its own shadow copy of what is on each square and edits it
    // from the Context in each event (including the castling rook hop and the
    // promotion glyph swap).
    //
    // Unity differences:
    //  * Swing builds a widget tree (JPanel/GridLayout/JLabel). Unity builds a
    //    GameObject hierarchy: each square is a GameObject with a SpriteRenderer,
    //    each piece a child with a disc sprite + TextMesh letter.
    //  * Swing's update() wraps everything in SwingUtilities.invokeLater because
    //    the game loop ran on the main thread and Swing paints on the EDT. Unity
    //    runs game logic and rendering on one main thread, so no marshalling.
    //  * Unity objects are created by AddComponent, never `new`, and lifetime is
    //    tied to the scene, hence the OnDestroy() unsubscribe.
    public class ChessBoardView : MonoBehaviour, IObserver
    {
        private static readonly Color LightSquare = new Color32(240, 217, 181, 255);
        private static readonly Color DarkSquare = new Color32(181, 136, 99, 255);
        private static readonly Color CheckSquare = new Color32(220, 70, 70, 255);
        private static readonly Color SelectedSquare = new Color32(246, 246, 105, 255);
        private static readonly Color TargetSquare = new Color32(170, 200, 110, 255);

        // Java used Unicode chess glyphs. Unity's built-in font does not reliably
        // contain them, so letters are the default. Set to true to try the glyphs.
        [SerializeField] private bool useUnicodeGlyphs = false;

        // TextMesh size in world units depends on fontSize * characterSize.
        // Tweak these in the Inspector if letters look too big or small.
        [SerializeField] private int fontSize = 96;
        [SerializeField] private float characterSize = 0.07f;

        private string King => useUnicodeGlyphs ? "♚" : "K";
        private string Queen => useUnicodeGlyphs ? "♛" : "Q";
        private string Rook => useUnicodeGlyphs ? "♜" : "R";
        private string Bishop => useUnicodeGlyphs ? "♝" : "B";
        private string Knight => useUnicodeGlyphs ? "♞" : "N";
        private string Pawn => useUnicodeGlyphs ? "♟" : "P";

        // Indexed [file, rank] with rank 0 = rank 1 (bottom). Java indexed
        // [row, col] with row 0 = rank 8 because Swing's GridLayout fills top-down;
        // Unity's world Y axis points up, so no flip is needed.
        private readonly SpriteRenderer[,] squares = new SpriteRenderer[8, 8];
        private readonly string[,] glyphs = new string[8, 8];
        private readonly bool[,] glyphIsWhite = new bool[8, 8];
        private readonly GameObject[,] pieceObjects = new GameObject[8, 8];

        private TextMesh statusBar;
        private Font font;
        private Sprite squareSprite;
        private Sprite discSprite;

        // Remembered so a later selection highlight does not erase the red check square.
        private bool checkActive;
        private bool checkedKingIsWhite;

        private void Awake()
        {
            font = LoadBuiltinFont();
            squareSprite = CreateSquareSprite();
            discSprite = CreateDiscSprite(64);

            BuildBoard();
            BuildLabels();
            statusBar = CreateText("StatusBar", new Vector3(0f, -4.9f, 0f), "White's Turn", Color.white, 0.6f);

            ResetSquareColors();
            InitializeStartingBoard();
        }

        private void OnDestroy()
        {
            EventBus.GetBus().RemoveObserver(this);
        }

        // ---------------------------------------------------------------- setup

        private void BuildBoard()
        {
            for (int file = 0; file < 8; file++)
            {
                for (int rank = 0; rank < 8; rank++)
                {
                    var go = new GameObject($"Square_{(char)('a' + file)}{rank + 1}");
                    go.transform.SetParent(transform, false);
                    go.transform.localPosition = SquareCenter(file, rank);
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = squareSprite;
                    sr.sortingOrder = 0;
                    squares[file, rank] = sr;
                }
            }
        }

        private void BuildLabels()
        {
            for (int i = 0; i < 8; i++)
            {
                CreateText($"Rank_{i + 1}", new Vector3(-4.4f, i - 3.5f, 0f), (i + 1).ToString(), Color.white, 0.5f);
                CreateText($"File_{(char)('a' + i)}", new Vector3(i - 3.5f, -4.35f, 0f), ((char)('a' + i)).ToString(), Color.white, 0.5f);
            }
        }

        private void InitializeStartingBoard()
        {
            string[] backRank = { Rook, Knight, Bishop, Queen, King, Bishop, Knight, Rook };
            for (int file = 0; file < 8; file++)
            {
                SetSquare(file, 7, backRank[file], false);
                SetSquare(file, 6, Pawn, false);
                SetSquare(file, 1, Pawn, true);
                SetSquare(file, 0, backRank[file], true);
            }
        }

        // ------------------------------------------------------------- observer

        // Java: update(Context ctx)
        public void UpdateObserver(Context ctx)
        {
            int[] start = ParseLocation(ctx.StartLocation);
            int[] end = ParseLocation(ctx.EndLocation);

            string piece = glyphs[start[0], start[1]];
            bool movingIsWhite = glyphIsWhite[start[0], start[1]];

            if (ctx.IsPromote)
            {
                piece = Queen;
            }

            if (ctx.IsCastle)
            {
                int rank = ctx.StartLocation[1] == '1' ? 0 : 7;
                bool kingSide = ctx.EndLocation[0] == 'g';
                int rookFromFile = kingSide ? 7 : 0;
                int rookToFile = kingSide ? 5 : 3;
                SetSquare(rookToFile, rank, glyphs[rookFromFile, rank], glyphIsWhite[rookFromFile, rank]);
                SetSquare(rookFromFile, rank, null, false);
            }

            SetSquare(end[0], end[1], piece, movingIsWhite);
            SetSquare(start[0], start[1], null, false);

            checkActive = ctx.IsCheck;
            checkedKingIsWhite = !movingIsWhite;
            ResetSquareColors();

            string status = ctx.StartLocation + " -> " + ctx.EndLocation;
            if (ctx.IsCapture) status += " | Capture!";
            if (ctx.IsCheck) status += " | CHECK!";
            statusBar.text = status;
        }

        // ------------------------------------------------- called by controller
        // (Not in the Java display: the console version had no click selection.)

        public void SetStatus(string text) => statusBar.text = text;

        public void ShowSelection(string fromSquare, IEnumerable<string> targets)
        {
            ResetSquareColors();
            if (fromSquare == null) return;

            int[] from = ParseLocation(fromSquare);
            squares[from[0], from[1]].color = SelectedSquare;
            if (targets == null) return;
            foreach (string t in targets)
            {
                if (t.Length != 2) continue; // skip "O-O"/"O-O-O"; controller maps g/c clicks to them
                int[] p = ParseLocation(t);
                squares[p[0], p[1]].color = TargetSquare;
            }
        }

        public bool TryGetSquareAt(Vector3 worldPoint, out string square)
        {
            Vector3 local = transform.InverseTransformPoint(worldPoint);
            int file = Mathf.FloorToInt(local.x + 4f);
            int rank = Mathf.FloorToInt(local.y + 4f);
            bool inside = file >= 0 && file < 8 && rank >= 0 && rank < 8;
            square = inside ? $"{(char)('a' + file)}{rank + 1}" : null;
            return inside;
        }

        // -------------------------------------------------------------- helpers

        private void ResetSquareColors()
        {
            for (int file = 0; file < 8; file++)
            {
                for (int rank = 0; rank < 8; rank++)
                {
                    // a1 is a dark square.
                    bool isLight = (file + rank) % 2 == 1;
                    squares[file, rank].color = isLight ? LightSquare : DarkSquare;
                }
            }
            if (checkActive) HighlightKingInCheck(checkedKingIsWhite);
        }

        private void HighlightKingInCheck(bool kingIsWhite)
        {
            for (int file = 0; file < 8; file++)
            {
                for (int rank = 0; rank < 8; rank++)
                {
                    if (glyphs[file, rank] == King && glyphIsWhite[file, rank] == kingIsWhite)
                    {
                        squares[file, rank].color = CheckSquare;
                        return;
                    }
                }
            }
        }

        private static int[] ParseLocation(string loc)
        {
            int file = char.ToLower(loc[0]) - 'a';
            int rank = loc[1] - '1';
            return new[] { file, rank };
        }

        private static Vector3 SquareCenter(int file, int rank) => new Vector3(file - 3.5f, rank - 3.5f, 0f);

        private void SetSquare(int file, int rank, string symbol, bool isWhite)
        {
            glyphs[file, rank] = symbol;
            glyphIsWhite[file, rank] = isWhite;

            if (pieceObjects[file, rank] != null)
            {
                Destroy(pieceObjects[file, rank]);
                pieceObjects[file, rank] = null;
            }
            if (string.IsNullOrEmpty(symbol)) return;

            var piece = new GameObject($"Piece_{symbol}");
            piece.transform.SetParent(squares[file, rank].transform, false);

            var disc = piece.AddComponent<SpriteRenderer>();
            disc.sprite = discSprite;
            disc.color = isWhite ? new Color(0.96f, 0.96f, 0.96f) : new Color(0.12f, 0.12f, 0.12f);
            disc.sortingOrder = 1;
            piece.transform.localScale = Vector3.one * 0.8f;

            var label = CreateText("Glyph", Vector3.zero, symbol, isWhite ? Color.black : Color.white, 1f);
            label.transform.SetParent(piece.transform, false);
            label.GetComponent<MeshRenderer>().sortingOrder = 2;

            pieceObjects[file, rank] = piece;
        }

        private TextMesh CreateText(string name, Vector3 localPos, string text, Color color, float scale)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = Vector3.one * scale;

            var tm = go.AddComponent<TextMesh>();
            tm.font = font;
            tm.fontSize = fontSize;
            tm.characterSize = characterSize;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = color;
            tm.text = text;

            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = font.material;
            mr.sortingOrder = 3;
            return tm;
        }

        private static Font LoadBuiltinFont()
        {
#if UNITY_2022_2_OR_NEWER
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
            return Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
        }

        // A 1x1 world-unit white square (Texture2D.whiteTexture is 4x4 px).
        private static Sprite CreateSquareSprite()
        {
            Texture2D tex = Texture2D.whiteTexture;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);
        }

        private static Sprite CreateDiscSprite(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            float r = size / 2f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                    float a = Mathf.Clamp01(r - d); // 1px anti-aliased edge
                    tex.SetPixel(x, y, new Color(1, 1, 1, a));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
