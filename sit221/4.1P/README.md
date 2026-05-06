# 4.1P — Advanced Sorting Algorithms
> Extends the ISorter\<K\> framework with divide-and-conquer algorithms approaching O(n log n) complexity.

## The Problem

O(n²) algorithms are pedagogically useful but practically limited. Moving to more sophisticated sorting strategies — algorithms used in real-world runtimes — requires understanding divide-and-conquer partitioning and how to integrate that complexity into an existing interface-driven framework without breaking the calling code.

## Methodology

- **Interface:** all new sorter classes implement the same `ISorter<K>` contract from 3.1P — `void Sort(Vector<K> data, IComparer<K> comparer)` — with no changes to calling code required
- **Divide-and-conquer approaches:** algorithms recursively partition the input, reducing comparisons from O(n²) to O(n log n) in the average or best case
- **In-place operation preserved:** advanced implementations continue to operate directly on `Vector<K>` where possible
- **IComparer\<K\> contract maintained:** all advanced sorters remain comparator-agnostic, consistent with the interface design from 3.1P
- **Vector enhancements:** the Vector class was extended with swap helpers and sub-range access methods to support more complex sort logic without breaking the public API (class file grew from 8.7 KB to 11 KB)

## Results

Comparative output showing advanced algorithms operating correctly on test vectors. The test harness from 3.1P remains valid without modification, confirming that the `ISorter<K>` abstraction is stable across algorithm complexity levels.

## Key Takeaway

New algorithm implementations slot into the existing framework without modifying calling code — a direct demonstration of the Open/Closed Principle in practice. The assessment also shows algorithmic progression: understanding when and why to move beyond O(n²), and how to evolve a codebase incrementally while preserving type safety and comparator injection.

## Files

| File | Description |
|------|-------------|
| `ConsoleApp1/` | Extended ISorter\<K\> implementations and enhanced Vector\<K\> |
