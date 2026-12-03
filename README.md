# OOP-Graduate-Paper-Code-Repo
Repository for our code examples showing the key differences between java and C#.

## Pass-by-reference and object mutation

These standalone examples demonstrate how C# can pass a struct variable by reference with `ref`, while Java passes an object reference by value. Both examples mutate the existing `PotionStats` state and print the values before and after transmutation.

### Run the C# example

From the repository root, run:

```powershell
dotnet run --project .\examples\pass-by-reference\csharp
```

### Run the Java example

From the repository root, compile and run:

```powershell
javac -d .\examples\pass-by-reference\java\out .\examples\pass-by-reference\java\Main.java
java -cp .\examples\pass-by-reference\java\out Main
```

Both examples should print:

```text
Before: Health=50, Toxicity=10
After: Health=-10, Toxicity=50
```

The Java example mutates an existing object; it does not need to allocate a new object for each mutation. Java passes the object reference by value, so the method can change the referenced object's fields, but it cannot replace the caller's reference itself.

## Numeric differences

These standalone examples compare binary floating-point rounding with decimal arithmetic and show the difference between Java's signed `byte` and C#'s unsigned `byte`.

### Run the C# example

From the repository root, run:

```powershell
dotnet run --project .\examples\numeric-differences\csharp
```

### Run the Java example

From the repository root, compile and run:

```powershell
javac -d .\examples\numeric-differences\java\out .\examples\numeric-differences\java\Main.java
java -cp .\examples\numeric-differences\java\out Main
```

Both examples show `0.30000000000000004` for the `double` sum and `0.3` for decimal arithmetic. The tax calculation rounds `1.005` to `1.01`. C# stores the RGB channel value `200` directly in `byte`; Java's signed `byte` prints `-56`, then converts back to unsigned `200`.

## Chess code
This is the chess code converted from our final project into C#/Unity. We have tested this ourselves, but don't recommend running it (not intented to be run on here, need the unity system).