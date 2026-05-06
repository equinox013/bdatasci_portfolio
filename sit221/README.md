# SIT221 — Data Structures & Algorithms
> Implements dynamic arrays, linked lists, and sorting algorithms from scratch in generic C#, without relying on standard library collections.

## Overview

SIT221 strips away .NET's collection library and requires building the core structures by hand in a statically typed, generic language. Assessments escalate from a basic dynamic array through extended search/mutation operations, three O(n²) sorting algorithms behind a shared interface, advanced O(n log n) sorters, and a full doubly linked list with sentinel nodes. An accompanying notebook analyses AVL tree behaviour with Graphviz visualisation.

## Assessments

| Folder | Description |
|--------|-------------|
| [1.1P](./1.1P/) | Generic Vector (dynamic array) — indexer, capacity doubling, Add/Remove |
| [2.1P](./2.1P/) | Vector extensions — positional insertion/deletion, expanded search, boundary-condition test suite |
| [3.1P](./3.1P/) | BubbleSort, SelectionSort, InsertionSort via ISorter\<K\> and IComparer\<K\> |
| [4.1P](./4.1P/) | Advanced sorting algorithms — divide-and-conquer implementations extending the ISorter\<K\> framework |
| [5.1P](./5.1P/) | Generic DoublyLinkedList — sentinel nodes, bidirectional traversal, private nested Node class |

## Tech Stack

`C#` `.NET` `Visual Studio` `Jupyter Notebook` `Graphviz`
