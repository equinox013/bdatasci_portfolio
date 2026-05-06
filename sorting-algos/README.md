# sorting-algos — Implementation, Visualisation & Empirical Complexity Analysis
> Six sorting algorithms benchmarked against theory — complexity class is observable at n=500, not just asymptotic abstraction.

## The Problem

Developers reach for O(n log n) as a talisman without examining whether their specific use case — nearly sorted input, small n, memory constraints — changes that calculus. This project implements six fundamental sorting algorithms, visualises their step-by-step mechanics, and empirically validates their theoretical time complexities through systematic benchmarking across best-case and worst-case input configurations.

## Methodology

**Visualisation (`Sorting_Algos.ipynb`)**
- Snapshot-based bar chart per step — array values as bar heights with swapped/moved elements highlighted
- Grid subplot layout showing algorithm progression through the array side-by-side
- Makes algorithmic invariants observable: MergeSort's divide-and-conquer structure, Quicksort's partition behaviour, InsertionSort's growing sorted prefix

**Complexity analysis (`Sorting_Algos_Time_Complexity.ipynb`)**
- Array sizes: n=5 to n=500 (step 5) — 99 data points per algorithm per case
- Best case: pre-sorted arrays; worst case: reverse-sorted arrays
- Measurement: `time` module wall-clock timing per sort call
- Curve fitting: line-of-best-fit regression on log-log scale to extract empirical growth rate exponent
- Head-to-head comparison: all 6 algorithms on identical test arrays

## Results

| Algorithm | Avg Case | Worst Case | Empirical Finding |
|-----------|----------|------------|-------------------|
| Introsort | O(n log n) | O(n log n) | Worst-case curve stays O(n log n) — HeapSort fallback at recursion depth 2*floor(log2(n)) confirmed effective |
| MergeSort | O(n log n) | O(n log n) | Consistent across all input orders; empirical curve matches theory tightly |
| Quicksort (random pivot) | O(n log n) | O(n²) | O(n²) worst case confirmed on reverse-sorted input; curve diverges from O(n log n) algorithms at n>200 |
| InsertionSort | O(n²) | O(n²) | Materially better best-case performance than Bubble/Selection on pre-sorted input — O(n) in the limit |
| SelectionSort | O(n²) | O(n²) | Consistent regardless of input order; minimises swaps |
| BubbleSort | O(n²) | O(n²) | Clear O(n²) growth; regression exponent close to 2.0 |

## Key Takeaway

Regression-derived growth rate exponents match theoretical predictions within measurement noise for all six algorithms. The empirical study confirms that complexity class is observable behaviour at n=500 — and that Introsort's hybrid design is the correct engineering response to Quicksort's O(n²) failure mode on adversarial input.

## Files

| File | Description |
|------|-------------|
| `Sorting_Algos.ipynb` | Algorithm implementations with step-by-step visualisation |
| `Sorting_Algos_Time_Complexity.ipynb` | Empirical complexity analysis and benchmarking |

No external datasets required — arrays are generated programmatically (`random`, `sorted`, `reversed`) within the notebooks.

```bash
pip install matplotlib pandas numpy
```

Run `Sorting_Algos.ipynb` first to verify implementations before running the timing study.
