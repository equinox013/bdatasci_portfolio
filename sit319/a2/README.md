# A2 — Paediatric Appendicitis Classification

> Appendicitis misdiagnosis in children carries a perforation rate of up to 57% when delayed — this project systematically regularises a feedforward neural network on real paediatric diagnostic data and analyses what the network learns layer by layer.

## The Problem

Binary classification: predict appendicitis diagnosis from 36 numerical clinical features drawn from the Paediatric Appendicitis Dataset (Zenodo). The stakes are clinically concrete — a false negative in a paediatric emergency setting means delayed surgery and elevated complication risk. The dataset spans 780 samples across train/validation/test splits, making regularisation strategy critical for generalisation.

## Methodology

Architecture: `Input(36) → Dense(64, ReLU) → Dense(32, ReLU) → Dense(1, sigmoid)`. Training config: Adam (lr=0.001), binary cross-entropy, batch size 32, early stopping (patience=10). Four regularisation strategies evaluated against an unregularised baseline. UMAP applied to intermediate layer activations (post-Dense(64) and post-Dense(32)) to visualise progressive class separation across depth.

## Results

| Strategy | Val AUC | Notes |
|----------|---------|-------|
| None (baseline) | ~0.72–0.75 | Moderate overfitting after epoch 10 |
| Dropout (p=0.3) | 0.785 | Slight underfitting — too aggressive for this dataset size |
| Batch Normalisation | 0.894 | Faster convergence; some overfitting in later epochs |
| **L2 (λ=0.001)** | **0.951** | Best generalisation — smooth val loss curve |

L2 regularisation is the clear winner for this dataset size and architecture. Dropout's stochastic noise at p=0.3 is too disruptive for 546 training samples.

## Key Takeaway

Demonstrates systematic regularisation evaluation discipline — not guessing a strategy, but empirically comparing four approaches on validation AUC. UMAP representation analysis confirms the network builds a meaningful hierarchical feature space, not just memorising training examples.

## Files

```
a2/
├── a2_new.ipynb          # Baseline, regularisation experiments, UMAP analysis
└── README.md
```

Dataset: Paediatric Appendicitis Dataset from [Zenodo](https://zenodo.org/). Place CSV in working directory. Not included in repo due to size.
