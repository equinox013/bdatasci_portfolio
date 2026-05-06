# 5.1P — Generic DoublyLinkedList
> Implements a type-safe doubly linked list in C# with sentinel nodes, bidirectional traversal, and a private nested Node class.

## The Problem

Arrays offer O(1) indexed access at the cost of expensive insertion. Linked lists invert that trade-off: O(1) head/tail insertion, O(n) lookup. Implementing a doubly linked list from scratch — with sentinel nodes to eliminate null-boundary checks — requires explicit management of bidirectional pointer links and deliberate decisions about API encapsulation.

## Methodology

- **Core class:** `DoublyLinkedList<T>` — a generic, bidirectionally linked sequence
- **Sentinel node design:** the list is bounded by two permanent dummy nodes (Head and Tail) that are never removed and never hold data values; every real element is inserted between them, eliminating special-casing for empty list operations and boundary insertions
- **Private nested Node class:** `Node` is defined as a private inner class of `DoublyLinkedList<T>`, holding the element value plus `Next` and `Prev` pointers; nesting it privately means consumers interact only with the public API, not raw node references
- **Null safety:** because sentinels are always present, `Next` and `Prev` at list boundaries point to sentinels rather than null — eliminating null dereference risk during traversal

**Complexity profile:**

| Operation | Complexity | Mechanism |
|-----------|------------|-----------|
| AddFirst(T) | O(1) | Insert after Head sentinel |
| AddLast(T) | O(1) | Insert before Tail sentinel |
| Find(T) | O(n) | Linear traversal from Head.Next |
| Remove(T) | O(n) | Find + pointer relinking |
| Forward traversal | O(n) | Follow Next pointers |
| Backward traversal | O(n) | Follow Prev pointers |

## Results

Console application demonstrates: construction of an empty list, sequential AddFirst/AddLast calls, forward and backward traversal output, Find with present and absent values, and Remove with pre/post state verification.

## Key Takeaway

The sentinel node pattern is a professional technique that eliminates entire categories of boundary-condition bugs by making the empty and non-empty cases structurally identical. Combined with a private nested Node type, this implementation demonstrates pointer-based data structure design, access control as an API decision, and the ability to articulate when a linked list is the right structure versus an array.

## Files

| File | Description |
|------|-------------|
| `5.1P/` | .NET project with DoublyLinkedList\<T\> implementation |
