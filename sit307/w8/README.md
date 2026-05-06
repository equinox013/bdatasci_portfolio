# W8 — SVM Kernels & Decision Trees: Electrical Grid Stability
> A 15.3 percentage point gap between linear and RBF SVM — the decision boundary here is strongly non-linear.

## The Problem

Power grid instability causes blackouts. Predicting whether a grid configuration is stable or unstable is a safety-critical binary classification task — the cost of a false negative (calling an unstable grid stable) is a real-world failure. This work systematically tests SVM kernel functions and Decision Tree depth to understand which configurations produce reliable classifiers and at what computational cost.

## Methodology

- **SVM kernel comparison:** evaluated Linear, Polynomial, and RBF kernels; RBF with default C=1.0 then tuned to C=10 to tighten the margin and capture finer structure
- **Decision Tree depth tuning:** evaluated depths 1 through 15; measured bias-variance trade-off empirically — shallow trees underfit, deep trees overfit on held-out data
- **Dataset:** 10,000 records, 14 features (reaction times, power consumption/generation coefficients), binary target

## Results

| Model | Configuration | Accuracy |
|-------|--------------|----------|
| SVM — Linear | default | 82.0% |
| SVM — Polynomial | default | 88.0% |
| SVM — RBF | C=1.0 | 96.0% |
| SVM — RBF | C=10 | **97.3%** |
| Decision Tree | depth=8 | 85.75% |

## Key Takeaway

The 15.3 percentage point gap between linear and RBF SVM confirms the electrical grid stability problem has non-linear structure that a linear classifier cannot capture regardless of regularisation. The Decision Tree depth curve provides a clean empirical illustration of the bias-variance trade-off — a result that is conceptually familiar but rarely demonstrated this cleanly on real data.

## Files

| File | Description |
|------|-------------|
| `w8_svm_dt.ipynb` | SVM kernel comparison, Decision Tree depth tuning |
