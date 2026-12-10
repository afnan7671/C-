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

These files contain **problem specifications**, not pre-written or tested solutions. Add your own `.cs` implementations and test cases as you solve the exercises. This keeps the repository an honest record of your hands-on work.

## Suggested solution checklist

- [ ] Correctness and edge cases covered
- [ ] Unit tests added and passing
- [ ] Complexity analyzed where applicable
- [ ] Input validation and error handling considered
- [ ] README updated with implementation status
