# 3.1P — Sorting Algorithms via ISorter Interface
> Implements BubbleSort, SelectionSort, and InsertionSort against a shared ISorter\<K\> interface with IComparer\<K\> injection.

## The Problem

Sorting is one of the most studied problems in computer science — not because it is hard, but because the design decisions it forces are instructive. Implementing three foundational algorithms against a shared interface makes them interchangeable at runtime and comparator-agnostic by design, exposing both algorithmic correctness and interface-driven architecture.

## Methodology

- **Interface contract:** every sorting class implements `void Sort(Vector<K> data, IComparer<K> comparer)`; sort order is injected at call time via `IComparer<K>`, not baked into the algorithm
- **BubbleSorter\<K\>:** adjacent swaps with early exit if no swaps occur in a pass; O(n²) worst case
- **SelectionSorter\<K\>:** finds minimum in unsorted segment and swaps into position; O(n²) worst case
- **InsertionSorter\<K\>:** shifts elements right until correct position found; O(n²) worst case
- All three operate **in-place** on `Vector<K>` — no auxiliary arrays, no LINQ, no standard library sort invocations
- `IComparer<K>` used for all element comparisons — makes each algorithm generic over any orderable type

## Results

The test harness runs each algorithm against identical input vectors using the same comparator. All three produce identical sorted output from identical input, validating correctness across structurally distinct implementations.

## Key Takeaway

Implementing three algorithms behind one interface demonstrates interface-driven design (behaviour through contracts, enabling substitutability), generic algorithm implementation (sorting logic agnostic to element type), and the comparator pattern — the same foundation used in every `Array.Sort` and `OrderBy` call in production .NET code.

## Files

| File | Description |
|------|-------------|
| `ConsoleApp1/` | ISorter\<K\> interface + BubbleSorter, SelectionSorter, InsertionSorter classes |
