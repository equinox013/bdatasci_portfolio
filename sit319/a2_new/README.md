# A2 (New) — MIT-BIH ECG Arrhythmia Classification

> Cardiac arrhythmia kills without warning — this project trains and regularises a feedforward neural network on the MIT-BIH Arrhythmia Database, a 5-class imbalanced ECG problem where misclassification has direct clinical consequences.

## The Problem

Five-class classification of ECG heartbeat signals: Normal (N), Ventricular Ectopic Beat (VEB), Supraventricular Ectopic Beat (SVEB), Fusion beat (F), and Unknown (Q). The dataset is severely imbalanced — ~90,000 Normal beats versus hundreds of rare arrhythmia instances — which is clinically realistic and analytically demanding. The target application is automated arrhythmia screening where false negatives carry life-threatening risk.

## Methodology

Architecture: `Input(32) → Dense(128, ReLU) → Dense(64, ReLU) → Dense(32, ReLU) → Dense(5, softmax)`. Training config: Adam (lr=0.001), categorical cross-entropy, batch size 64, EarlyStopping, TensorBoard logging. Regularised model applies Dropout + BatchNorm + ReduceLROnPlateau (lr reduced to 0.0005 at epoch 29). UMAP applied to all 4 layer activations to visualise progressive class separation — from fully entangled input space to near-linear separability at the final hidden layer.

## Results

| Model | Train Accuracy | Val Accuracy | Notes |
|-------|---------------|-------------|-------|
| Baseline (no regularisation) | 99.3% | 98.8% | Overfitting begins epoch 5; train/val divergence accelerates through epoch 15 |
| **Regularised (Dropout + BN + ReduceLR)** | **97.8%** | **98.7%** | Smooth convergence; slight train accuracy reduction is the intended outcome |

UMAP progression: Input features → all 5 classes entangled. Layer 1 (128 units) → Normal cluster separates. Layer 2 (64 units) → VEB and SVEB begin differentiating. Layer 3 (32 units) → near-linear separability across all 5 classes.

## Key Takeaway

Demonstrates that principled regularisation on a large-scale imbalanced clinical dataset can maintain high validation accuracy while eliminating the overfitting trajectory visible in the baseline. The UMAP analysis provides interpretable evidence that architectural depth is warranted, not arbitrary.

## Files

```
a2_new/
├── a2_new.ipynb          # Baseline, regularisation, UMAP analysis
└── README.md
```

`MIT-BIH Arrhythmia Database.csv` (43.4 MB) excluded from repo. Obtain from [PhysioNet](https://physionet.org/content/mitdb/).
