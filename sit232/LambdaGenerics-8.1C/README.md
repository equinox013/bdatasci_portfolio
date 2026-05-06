# 8.1C — Generic Stack with Lambda Queries
> A type-safe `Stack<T>` extended with `Func<T,bool>` delegate methods — generic programming meets functional style.

## The Problem

A stack is simple. A stack that accepts functions as arguments — and applies them to find, filter, and remove elements at runtime — is where generic programming meets functional style. The challenge is designing an API that is both type-safe across any T and callable with inline lambda expressions, matching how production C# LINQ-style APIs work.

## Methodology

**Core class:** `Stack<T>` — a LIFO structure extended with: `Find(Func<T,bool> predicate)` returning the first matching element, `FindAll(Func<T,bool> predicate)` returning all matching elements as `List<T>`, `RemoveAll(Func<T,bool> predicate)` removing all matching elements in place, `Max()` and `Min()` returning extremes by natural order. Predicates are passed as delegates — the Stack applies them without knowing what the condition is. `Comparer<T>.Default` is used for `Max()` and `Min()`, making the same implementation correct for `int`, `string`, `DateTime`, or any `IComparable<T>` type without casting or type-checking. The implementation handles both reference types (where default is null) and value types (where default is 0 or equivalent).

## Results / Output

Console program building a stack of values, then exercising all query methods with various lambda predicates, printing results and stack state after `RemoveAll`.

## Key Takeaway

Demonstrates generic class design, `Func<T,bool>` delegate parameters (higher-order functions in C#), and `Comparer<T>.Default` — the idiomatic pattern for writing reusable, type-safe utility structures designed to be called with inline lambdas.

## Files

```
LambdaGenerics-8.1C/
└── (C# source files — generic Stack<T> with query methods and console test program)
```
