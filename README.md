# OOP-Graduate-Paper-Code-Repo
Repository for a Graduate Research Paper comparing Java and C# when it comes to object oriented work.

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
