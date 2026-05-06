# AC7 — Video Action Recognition and Face Recognition via Computer Vision Feature Engineering

> Human actions in video are defined by how pixels move, not just where they are — this assessment extracts spatial, temporal, and edge features from raw video clips to distinguish action classes using pure computer vision feature engineering, no deep learning.

## The Problem

Two computer vision tasks with complementary feature engineering challenges. Part A: distinguish boxing vs handwaving from KTH Action Recognition benchmark video clips — where the discriminating signal is temporal (motion direction and magnitude), not spatial (both actions occupy similar frame regions). Part B: identify individuals from Labeled Faces in the Wild (LFW) — a high-dimensional pixel-space problem requiring principled dimensionality reduction before any classifier can be effective.

## Methodology

**Part A — KTH Action Recognition:**

Three feature types extracted and aggregated across all frames per clip:

| Feature | Method | Aggregation |
|---------|--------|-------------|
| HOG (Histogram of Oriented Gradients) | OpenCV HOG descriptor — spatial texture and shape from gradient orientations | Mean-pooled across frames |
| Dense Optical Flow (Farneback) | OpenCV calcOpticalFlowFarneback — per-pixel motion vectors between consecutive frame pairs | Mean motion magnitude across frame pairs |
| Canny Edge Density | OpenCV Canny — edge pixels as fraction of total frame pixels | Mean edge density across frames |

Feature selection: ANOVA F-test (SelectKBest, f_classif) and RFE (Recursive Feature Elimination with LogisticRegression) applied and compared. Classification: LogisticRegression, 70/30 stratified split, StandardScaler preprocessing. Evaluation: classification reports for three conditions — all features, filter-selected (ANOVA), wrapper-selected (RFE).

**Part B — LFW Face Recognition:**

Pipeline: StandardScaler normalisation on raw pixel values → PCA with whitening (150 components) → top-15 eigenfaces visualised → SVM-RBF classifier (C=1000, gamma=0.005, class_weight='balanced'). The `class_weight='balanced'` parameter is required — LFW is imbalanced by construction, and without it the SVM optimises for majority-class accuracy at the expense of minority subjects.

## Results

Classification reports generated for: all HOG+optical flow+edge features, ANOVA-selected subset, and RFE-selected subset — demonstrating measurable accuracy differences between selection strategies. PCA whitening reduces the pixel-space dimensionality to 150 principal components while decorrelating them for better SVM conditioning. Eigenface visualisation confirms which pixel patterns explain the most variance in face images.

## Key Takeaway

HOG + optical flow + edge density is a standard baseline feature set for action recognition systems operating under compute constraints. Demonstrates rigorous comparison of filter vs wrapper selection — not just applying one method — and highlights the whitening step in PCA that naive implementations omit, which materially affects SVM kernel conditioning for pixel-space data.

## Files

```
activeclass7/
├── README.md
└── *.ipynb       # Full pipeline: feature extraction → selection → classification → evaluation
```

KTH Action Recognition `.avi` clips excluded from repo (public benchmark). Source from [KTH dataset](https://www.csc.kth.se/cvap/actions/). Place in working directory before running. LFW loaded automatically via `sklearn.datasets.fetch_lfw_people()`.
