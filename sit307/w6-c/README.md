# W6-C — Multi-Class Classification: Cirrhosis Prognosis + SMOTE
> Full scikit-learn pipeline on a 418-record imbalanced medical dataset — correct SMOTE implementation avoids a common leakage pitfall.

## The Problem

Cirrhosis is a late-stage liver condition with three clinical outcomes: death (D), liver transplant candidacy (C), and compensated/stable (CL). Predicting which outcome a patient faces matters for treatment prioritisation — but the dataset is small (418 records), the classes are imbalanced, and the features include both numeric and categorical clinical variables with missing values.

## Methodology

- **Preprocessing pipeline:** `ColumnTransformer` with two branches — median imputation for numeric features, most-frequent imputation for categoricals; one-hot encoding for categorical variables; pipeline structure ensures no data leakage between train and test folds
- **Model comparison:** Logistic Regression (multinomial), Random Forest, Gradient Boosting
- **SMOTE oversampling:** applied to training folds only (within cross-validation) to prevent leakage; Gradient Boosting + SMOTE achieved a meaningful lift on this small dataset
- **Feature importance:** permutation importance identified Bilirubin and Albumin as top two predictors — consistent with clinical knowledge of liver function markers
- **Bonus sub-task:** KMeans on MNIST digits (k=10); dimensionality reduction comparison — PCA vs t-SNE vs UMAP

## Results

| Model | F1-macro |
|-------|----------|
| Logistic Regression | baseline |
| Random Forest | intermediate |
| Gradient Boosting | 0.673 |
| Gradient Boosting + SMOTE | **0.701** |

| Rank | Top Predictor (Permutation Importance) |
|------|----------------------------------------|
| 1 | Bilirubin |
| 2 | Albumin |

| MNIST Clustering (KMeans, k=10) | Value |
|----------------------------------|-------|
| ARI | 0.469 |
| NMI | 0.627 |

## Key Takeaway

On a 418-record, 3-class imbalanced dataset, a 0.028 F1-macro improvement from SMOTE is material. The permutation importance output maps directly onto clinical understanding — models that agree with domain knowledge are more likely to be trusted and deployed, demonstrating the link between model interpretability and practical adoption.

## Files

| File | Description |
|------|-------------|
| `w6c_multiclass.ipynb` | Full pipeline, SMOTE, feature importance, digit clustering sub-task |
