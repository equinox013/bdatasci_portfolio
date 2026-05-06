# W4 — Unsupervised Learning: Clustering & Dimensionality Reduction
> Testing whether geometry alone recovers meaningful groupings — without labels to guide it.

## The Problem

Clustering forces a fundamental question: can an algorithm find structure in unlabelled data? This work applies unsupervised methods to two biologically distinct problems — obesity risk profiles and gene expression patterns — where ground truth exists but is deliberately withheld during training. The goal is to measure how well geometric structure alone recovers meaningful groupings.

## Methodology

- **KMeans vs KMeans++:** evaluated both initialisation strategies with silhouette score as the selection criterion; optimal k = 2 despite 7 ground-truth obesity classes — reveals that KMeans finds the dominant geometric split, not the clinically meaningful partition
- **DBSCAN:** eps = 1.3, min_samples = 5; produced 44 clusters with 902 noise points (~43% of records flagged as outliers)
- **PCA:** reduced to 3 principal components explaining ~36% of total variance; used to quantify the clustering fidelity cost of dimensionality reduction
- **Evaluation:** Adjusted Rand Index (ARI) and Normalised Mutual Information (NMI) against withheld ground truth

## Results

| Method | Configuration | ARI |
|--------|--------------|-----|
| KMeans | k=2, original features | 0.80 |
| KMeans | k=2, PCA-reduced (3 components) | 0.61 |
| DBSCAN | eps=1.3, min_samples=5 | — (44 clusters, 902 noise pts) |

## Key Takeaway

The gap between silhouette-optimal k=2 and ground-truth k=7 is the central finding — silhouette score optimises for geometric compactness and separation, with no mechanism to align with clinical taxonomy. The ARI drop from 0.80 to 0.61 under PCA quantifies the concrete cost of trading clustering fidelity for interpretability.

## Files

| File | Description |
|------|-------------|
| `w4_clustering.ipynb` | Full clustering and PCA notebook |

> **Data note:** `data.csv` (196.6 MB) is excluded from version control.
