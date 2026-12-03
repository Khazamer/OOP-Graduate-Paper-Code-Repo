# OOADChess — Unity (C#) port

A C# / Unity port of [antony-zhao/OOADChess](https://github.com/antony-zhao/OOADChess).
It keeps the original classes and design patterns (Strategy, Observer, Factory, Builder,
Singleton) and changes things only where C# or Unity require it. Comments marked
`// Java:` in each file say which source file it comes from and why it differs.

## Setup (Unity 2022.3 LTS or Unity 6)

1. In Unity Hub, create a new **2D (Built-In Render Pipeline)** project. Other templates work too.
2. Copy the `Assets/Chess` folder into the new project's `Assets/` folder.
3. Open any scene (the default empty one is fine) and press **Play**. A `[RuntimeInitializeOnLoadMethod]`
   bootstrap builds the camera, board and game at runtime, so you don't need to set up a scene or prefabs.
4. Tests: **Window → General → Test Runner → EditMode → Run All**.

This is a drop-in folder, not a full project, because `ProjectSettings/` and `Packages/manifest.json`
depend on the Unity version. Your installed editor generates them.

**Controls:** click a piece (its legal moves are highlighted), then click a destination. To castle,
click the king and then g1/c1 (or g8/c8). The top-left text box also takes moves in the Java console
format (`e2 e4`, `e1 O-O`).

## File mapping

| Java (`src/main/java`) | C# (`Assets/Chess/Scripts`) | Notes |
|---|---|---|
| `board/Board.java` | `Core/Board.cs` | `record Move` → namespace-level `readonly struct Move` (see below) |
| `piece/Piece.java`, `PieceFactory.java` | `Pieces/Piece.cs`, `PieceFactory.cs` | getters → properties |
| `strategy/Strategy.java` | `Strategies/Strategy.cs` | explicit `virtual`/`override` |
| `strategy/{Pawn,Knight,…}Strategy.java` | `Strategies/PieceStrategies.cs` | grouped into one file (C# allows it) |
| `observers/Observer.java` | `Observers/IObserver.cs` | abstract class → interface |
| `observers/EventBus.java` | `Observers/EventBus.cs` | same eager singleton |
| `observers/Context.java` | `Observers/Context.cs` | same Builder; fields `internal` |
| `observers/ChessBoardDisplay.java` (Swing) | `Observers/ChessBoardView.cs` (MonoBehaviour) | GameObjects + SpriteRenderer/TextMesh |
| `gameplay/PlayChess.java` | `Gameplay/PlayChess.cs` | blocking loop → event-driven |
| `gameplay/ChessGameLauncher.java` | `Gameplay/ChessGameLauncher.cs` | `main()` → bootstrap + `Start()`/`Update()` |
| `test/.../BoardTest.java`, `RandomPlayTest.java` (JUnit 5) | `Tests/EditMode/*.cs` (NUnit) | same 11 tests |

## Differences worth discussing

**Engine and architecture (Unity vs. a plain Java app)**
- **Control flow is inverted.** Java's `PlayChess.play()` runs `while(true)` and blocks on `Scanner`.
  Unity owns the main loop and calls `Update()` every frame, so blocking freezes the engine. Input
  arrives as events (`SubmitMove`), and the game-over check runs after each move.
- **No `main()`.** The engine creates objects and calls lifecycle hooks (`Awake`, `Start`, `Update`,
  `OnGUI`, `OnDestroy`). Components are created with `AddComponent<T>()`, never `new`.
- **Observer can't be an abstract base class.** A view must inherit `MonoBehaviour`, and C# has single
  inheritance, so `Observer` becomes `IObserver`.
- **Threading.** Swing needs `SwingUtilities.invokeLater` because it paints on its own thread (the EDT).
  Unity runs game logic and rendering on one main thread, so that wrapper goes away.
- **Singleton lifetime.** A static `EventBus` outlives Play Mode if domain reload is disabled
  ("Enter Play Mode Options"), so the view unsubscribes in `OnDestroy()`.
  The JVM never has this problem because it exits when the game ends.
- **Separating logic from the engine.** Everything except `ChessBoardView` and `ChessGameLauncher` is
  plain C# with no `UnityEngine` reference, so the logic tests run in Edit Mode without a scene. Unity
  pushes you toward this split. The Java code already had it.
- **Coordinates.** Swing's `GridLayout` fills from the top, so the Java display flips rows (`8 - rank`).
  Unity's world Y axis points up, so rank 1 is simply row 0.

**Language (Java vs. C#)**
- Methods are non-virtual by default in C#. Every overridden method needs `virtual` in the base class and
  `override` in the subclass. In Java, `PawnStrategy.move()` overrides `Strategy.move()` implicitly.
- **Name clash:** C# uses PascalCase for both types and methods, so a nested `Move` type and a
  `Board.Move()` method collide (CS0102). Java avoids the clash only because its method is lowercase.
- Records need an `IsExternalInit` shim in Unity's C# 9, so `Move` is a `readonly struct`.
- `List.of(col, row)` used as a pair → value tuple `(int Col, int Row)`.
- Streams `.stream().filter().toList()` → LINQ `.Where().ToList()`. Switch expressions are nearly identical.
- **Nested-class access is asymmetric in C#.** Java's outer `Context` can read `Builder`'s private
  fields. In C# it can't, so those fields are `internal`.
- **Boxing.** The JUnit tests use `assertSame(2, board.getGameOver())`. That passes only because Java
  caches boxed `Integer` values between -128 and 127. The NUnit versions use `AreEqual`, since C# boxing
  always allocates a new object.
- `java.util.Random(42)` and `System.Random(42)` produce different sequences, so the random-play tests
  play different games.

## Behavior kept from the original

The rule logic is ported as written, including these quirks of the original
(verified by running both versions):
- Pawn forward moves use `slidingMoves`, which includes the first occupied square, so **pawns can
  capture straight ahead**. Example: after Fool's Mate (`f2 f3, e7 e5, g2 g4, d8 h4`), both versions
  report `h2→h4` (capturing the queen) as legal, so the mate is not detected.
- No en passant. Pawns always promote to a queen.
- `Context.isMate` and `successfulMove` are never set. `EventBus.updateEventBus()` is an empty no-op.
