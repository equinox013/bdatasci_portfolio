# AC3 — Feature Pair Enumeration on the Iris Dataset

> Not all features are created equal — this assessment empirically ranks every 2-feature combination in the Iris dataset through exhaustive combinatorial evaluation, producing an evidence-based selection rather than a heuristic guess.

## The Problem

Feature selection is often treated as a heuristic process — drop correlated features, keep high-variance ones. This assessment challenges that approach by exhaustively enumerating all C(4,2) = 6 two-feature combinations on the Iris dataset (150 samples, 4 features, 3 classes) and ranking each pair by downstream model performance. The question is whether the "intuitively important" features actually produce the best classifier, or whether the empirical ranking differs from expectation.

## Methodology

Dataset: Iris (sklearn.datasets.load_iris) — sepal length, sepal width, petal length, petal width across 3 species classes. For each of the 6 two-feature combinations: subset the feature matrix to the 2 selected columns, train a RandomForestClassifier on the subset, record classification accuracy. Output: ranked table of all 6 feature pairs by accuracy — empirical identification of which measurements carry the most discriminative signal.

## Results

Petal measurements (petal length + petal width) outperform all sepal-containing combinations for Iris classification. Sepal dimensions overlap substantially across species; petal dimensions provide near-linear class boundaries. This result is consistent with the botanical literature on Iris taxonomy and validates the exhaustive enumeration approach against prior domain knowledge.

## Key Takeaway

Demonstrates filter-based feature selection thinking — evaluating subsets by downstream model performance before committing to a full feature set, rather than applying arbitrary dimensionality reduction. Exhaustive search establishes a performance ceiling against which greedy selection methods can be benchmarked.

## Files

```
activeclass3/
├── README.md
└── *.ipynb       # Enumeration implementation and ranked results
```

All data loaded via `sklearn.datasets.load_iris()` — no external files required.
