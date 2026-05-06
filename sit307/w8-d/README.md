# W8-D — Melbourne Housing Price Predictor
> A production ML pipeline — raw property data to a deployed Streamlit web application.

## The Problem

Melbourne's residential property market is one of the least transparent in Australia. Sale prices vary by hundreds of thousands of dollars across suburbs, property types, and physical configurations — and most buyers have no systematic way to evaluate whether a listed price reflects the underlying data. This project builds a machine learning pipeline that takes suburb, property type, and physical characteristics as input and returns a predicted sale price, then deploys that model as a live web application any user can interact with.

## Methodology

**Preprocessing**
- Dropped `BuildingArea` and `YearBuilt` — both exceeded 50% missingness; imputing majority-missing columns introduces more noise than signal
- Median imputation (skew-robust) for remaining continuous features
- One-hot encoding for `Suburb` (335 unique values) and property `Type`
- Final feature count: 19 features

**Model Selection — 5-Fold Cross-Validation**

Three model families evaluated under identical 5-fold CV:

| Model | MAE (AUD) | R² |
|-------|-----------|-----|
| Linear Regression | $246,000 | 0.652 |
| Decision Tree | $229,000 | 0.625 |
| **Random Forest** | **$169,000** | **0.790** |

**Feature Importance (Random Forest)**

| Rank | Feature | Interpretation |
|------|---------|---------------|
| 1 | Rooms | Direct proxy for property size |
| 2 | Latitude | North-south spatial value gradient |
| 3 | Distance to CBD | Accessibility premium |
| 4 | Landsize | Land component of property value |
| 5 | Type_h (house vs unit) | Structural price floor difference |

**Streamlit Deployment**
- Users specify suburb (dropdown of all 335 training suburbs), property type, rooms, bathrooms, car spaces, and land size
- Distance to CBD computed internally using the Haversine formula applied to embedded suburb centroid coordinates — the user never needs to know their suburb's coordinates
- Trained pipeline serialised via `joblib`; tracked with Git LFS

## Results

| Metric | Value |
|--------|-------|
| Best model | Random Forest |
| MAE | $169,000 AUD |
| R² | 0.790 |
| Training records | 13,540 (2016–2017 Melbourne sales) |
| Deployment | Streamlit web application |

## Key Takeaway

The $77k MAE reduction over Linear Regression and 0.138 R² improvement demonstrate that tree ensembles capture non-linear interactions between suburb, land size, and property type that a linear model cannot represent. Geography dominates the feature importance ranking — Latitude and Distance-to-CBD together confirm location as the primary price driver, consistent with industry knowledge. The full pipeline from raw data to a running web application demonstrates end-to-end production ML workflow.

## Files

| File | Description |
|------|-------------|
| `app.py` | Streamlit application |
| `w8d_housing_pipeline.ipynb` | Full training, evaluation, and model export notebook |
| `random_forest_pipeline.joblib` | Serialised model (Git LFS tracked — run `git lfs pull` after cloning) |
| `requirements.txt` | Python dependencies |

### Running Locally

```bash
pip install -r requirements.txt
streamlit run app.py
```

> **Model note:** `random_forest_pipeline.joblib` is tracked via Git LFS. Run `git lfs pull` after cloning to retrieve the model file before running the application.
