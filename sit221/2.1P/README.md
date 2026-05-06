# 2.1P — Vector Extensions
> Extends the generic Vector\<K\> with positional insertion, index-based deletion, and a boundary-condition test suite.

## The Problem

A minimal dynamic array handles the basic cases. Real data structures handle the edge cases. This assessment extends `Vector<K>` from 1.1P with a richer API — more targeted insertion and deletion, expanded search semantics, and a test suite designed specifically to expose boundary failures at empty, single-element, and endpoint states.

## Methodology

- **`Insert(int index, K item)`:** inserts at an arbitrary position, shifting elements right; includes bounds validation and triggers a resize if at capacity
- **`RemoveAt(int index)`:** deletes the element at a specific index (rather than by value), shifting elements left
- **Extended search:** additional overloads or methods for finding elements beyond simple value equality
- **Edge case handling:** insert at index 0 (prepend), insert at `Count` (append equivalent), remove from an empty vector, remove the only element
- **Expanded test suite:** exercises boundary conditions systematically — empty state operations, single-element state transitions, and operations at both ends of the array; structured as a readable specification of expected behaviour

## Results

Console output demonstrating correct state after each operation sequence, with particular attention to index correctness after insertions and deletions at non-trivial positions.

## Key Takeaway

Extends the generic container pattern with positional mutation operations, demonstrating bounds checking and defensive programming in array manipulation, test-driven thinking centred on boundary conditions rather than the happy path, and the API design distinction between value-based and index-based removal as separate method concerns.

## Files

| File | Description |
|------|-------------|
| `ConsoleApp1/` | .NET project with extended Vector\<K\> and test program |
