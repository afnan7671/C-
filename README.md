# C# Coding Practice — 75 Challenging Problems

A structured C# practice collection covering algorithms, data structures, object-oriented design, concurrency, LINQ, advanced language features, real-world application design, and testing.

## Repository contents

- [Arrays and Strings](./01_Arrays_Strings.md) — 10 problems
- [Data Structures](./02_Data_Structures.md) — 10 problems
- [Algorithms and Graphs](./03_Algorithms_Graphs.md) — 10 problems
- [OOP and Design Patterns](./04_OOP_Design_Patterns.md) — 10 problems
- [Concurrency and Runtime](./05_Concurrency_Runtime.md) — 10 problems
- [LINQ and Advanced C#](./06_LINQ_Advanced_CSharp.md) — 10 problems
- [Real-World Application Projects](./07_Real_World_Applications.md) — 10 problems
- [Testing, Quality, and File Processing](./08_Testing_Quality_File_Processing.md) — 5 problems

**Total: 75 problems.**

## C# solution code

The repository now includes C# source implementations in the `Solutions/` directory:

- [Arrays and strings](./Solutions/01_ArraysAndStrings.cs)
- [Data structures](./Solutions/02_DataStructures.cs)
- [Algorithms and graphs](./Solutions/03_AlgorithmsAndGraphs.cs)
- [OOP and design examples](./Solutions/04_OopAndDesign.cs)
- [Concurrency and async patterns](./Solutions/05_Concurrency.cs)
- [LINQ and advanced C#](./Solutions/06_LinqAndAdvancedCSharp.cs)
- [Real-world application examples](./Solutions/07_RealWorldApplications.cs)
- [Testing and quality examples](./Solutions/08_TestingAndQuality.cs)
- [TCP chat server and console banking example](./Solutions/09_ChatAndConsole.cs)

A .NET 8 project file is included: [CSharpPractice.csproj](./CSharpPractice.csproj).

Build locally with:

```bash
dotnet build CSharpPractice.csproj
```

The source files provide reference implementations and learning examples for the problem set. A few large system-design exercises are intentionally simplified demonstrations rather than production-ready systems; read each class's limitations and extend it with validation, persistence, tests, and security controls before using it in a real application.

## Recommended workflow

1. Read the problem requirements and write your own implementation before looking up approaches.
2. Use a separate class or project for each solution. Keep the problem ID in the filename (for example, `P01_TwoSum.cs`).
3. Add unit tests for typical cases, boundary cases, invalid input, and concurrency where relevant.
4. Document time and space complexity for algorithmic solutions.
5. Use meaningful names, nullable reference types, and clear exception handling.
6. Commit solutions as you complete them; do not mark a problem complete until it is implemented and tested.

## Suggested local setup

Install a supported .NET SDK, then create a solution and test project:

```bash
dotnet new sln -n CSharpPractice
dotnet new console -n CSharpPractice.App
dotnet new xunit -n CSharpPractice.Tests
dotnet sln add CSharpPractice.App CSharpPractice.Tests
dotnet test
```

## Important

The numbered topic files contain **problem specifications**. The `Solutions/` folder now contains corresponding C# reference implementations and examples. Review, run, test, and modify each implementation yourself; the code has not been compiled in this workspace because a .NET SDK is unavailable here.

## Suggested solution checklist

- [ ] Correctness and edge cases covered
- [ ] Unit tests added and passing
- [ ] Complexity analyzed where applicable
- [ ] Input validation and error handling considered
- [ ] README updated with implementation status
