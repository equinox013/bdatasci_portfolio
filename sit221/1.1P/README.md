# 1.1P — Generic Vector (Dynamic Array)
> Implements a dynamically resizing array in C# with indexed access, append, removal, and capacity doubling — without using List\<T\>.

## The Problem

The `List<T>` type in .NET is ubiquitous but its internals are rarely examined. This assessment implements the same core mechanism from scratch: a dynamically resizing array that exposes indexed access, append, removal, and search while managing its own capacity in response to growth. Building it manually forces precision about what "dynamic" actually costs.

## Methodology

- **Core class:** `Vector<K>` — a generic container backed by a fixed-size internal array that resizes on demand
- **Generic type parameter `K`:** type-safe without casting or boxing
- **Indexer (`this[int index]`):** exposes array-style access via C#'s operator override on the class
- **Capacity doubling:** when `Add()` is called on a full backing array, a new array of double the current capacity is allocated and elements are copied across — amortised O(1) append
- **`Add(K item)`:** appends to the next available index, triggering resize if at capacity
- **`Remove(K item)`:** locates the first matching element by value equality and shifts subsequent elements left; O(n)
- **`IndexOf(K item)`:** linear scan returning the zero-based index of the first match, or -1 if not found
- **`Count` vs `Capacity`:** both the number of live elements and the allocated backing array size tracked as separate properties

## Results

Console application exercises the Vector through a test sequence: sequential adds triggering at least one resize, indexed reads, `IndexOf` queries, and `Remove` calls verified by post-removal state inspection. Output demonstrates correct count tracking and index shifting after removal.

## Key Takeaway

Implementing a generic dynamic array in a statically typed language demonstrates: generic type design, operator overloading via the indexer pattern, manual array management within a managed runtime, and amortised complexity reasoning. These are the mechanics hidden behind every `List<T>` usage in production .NET code.

## Files

| File | Description |
|------|-------------|
| `Source Files/` | .cs source files |
| `ConsoleApp1/` | .NET project (solution, .csproj, Program.cs) |
