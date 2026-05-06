# W6 — Binary Classification: Bank Marketing
> Accuracy is a misleading metric under class imbalance — this work isolates the problem.

## The Problem

A bank runs telemarketing campaigns to sell term deposit subscriptions. Most customers say no. The classification task is straightforward on paper — predict yes/no — but the real problem is class imbalance: when the positive class is rare, a model can achieve high accuracy simply by predicting the majority class constantly. This work measures where that trade-off sits for two classical algorithms.

## Methodology

- **Logistic Regression:** baseline model with L2 regularisation; hyperparameter search via GridSearchCV — optimal C = 1.0, penalty = L2; L1 vs L2 performance was nearly identical, regularisation type had marginal effect
- **K-Nearest Neighbours:** grid search over k — optimal k = 13
- **Evaluation:** accuracy, per-class recall, and AUC to expose the imbalance problem that aggregate accuracy hides

## Results

| Model | Accuracy | Recall (positive class) | AUC |
|-------|----------|-------------------------|-----|
| Logistic Regression (C=1.0, L2) | 89.1% | 21.7% | 0.871 |
| KNN (k=13) | — | 26.6% | 0.854 |

## Key Takeaway

89% accuracy sounds strong — 21.7% recall on the positive class tells the real story: the model misses approximately 4 out of every 5 actual subscribers. Neither model adequately handles the imbalance without explicit correction; this exercise isolates the problem rather than solving it. SMOTE-based correction is explored in `w6-c`.

## Files

| File | Description |
|------|-------------|
| `w6_classification.ipynb` | LR and KNN training, evaluation, GridSearchCV |
