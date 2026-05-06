# AC5 — Power Transformation and Permutation Feature Importance

> Raw features lie — skewed distributions compress variance at the model-relevant end of the scale, mislead linear models, and inflate the apparent importance of high-magnitude outliers. This assessment applies Box-Cox power transformations to correct distributional problems, then uses permutation importance to rank what actually matters after fixing the inputs.

## The Problem

Two datasets with different feature engineering challenges: Online News Popularity (continuous numeric features measuring article characteristics — shares, keywords, NLP metrics) with severe right-skew in multiple columns, and Breast Cancer Wisconsin (30 numeric features, binary classification) as a baseline classification benchmark. The core question is whether fixing distributional problems before modelling improves downstream model behaviour, and which features the model actually depends on once the data is corrected.

## Methodology

Week 5 — Correlation analysis and subset comparison: Pearson correlation heatmap across all numeric features to identify redundant pairs (|r| > 0.8). Two feature subsets defined — least-correlated (maximum information diversity) and most-correlated (maximum redundancy). RandomForestClassifier trained on each subset; accuracy compared to quantify the cost of feature redundancy. Breast Cancer baseline: LogisticRegression trained on all 30 features to establish classification ceiling.

Week 6 — Box-Cox transformation and permutation importance: skewness analysis to identify top-5 most skewed features in Online News Popularity. Box-Cox power transformation applied to each (requires strictly positive values). Side-by-side histograms before and after transformation confirm normalisation. Permutation importance (permutation_importance, 10 repeats, n_jobs=2) on RandomForestClassifier (n_estimators=5) — each feature shuffled 10 times, importance = mean accuracy drop across shuffles.

## Results

Key outputs: correlation heatmap identifying redundant feature clusters; accuracy comparison between least-correlated vs most-correlated subsets; Box-Cox transformation histograms (before/after for 5 features); permutation importance bar chart with confidence intervals across 10 repeats. Accuracy comparison quantifies the redundancy penalty — most-correlated subsets underperform on held-out data.

## Key Takeaway

Demonstrates the distinction between correlation-based redundancy (a data property) and permutation importance (a model-dependent property) — two complementary lenses that together give a complete picture of feature utility. Box-Cox transformation is applied as a principled normalisation strategy, not arbitrary log-transform, with visual confirmation of distributional correction.

## Files

```
activeclass5/
├── README.md
└── *.ipynb       # Full analysis: correlation → transformation → importance
```

`OnlineNewsPopularity.csv` (23.2 MB) excluded from repo. Source from [UCI ML Repository](https://archive.ics.uci.edu/dataset/332/online+news+popularity). Place in working directory before running. Breast Cancer data loaded via `sklearn.datasets.load_breast_cancer()`.
