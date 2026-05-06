# A3 (New) — Facial Emotion Recognition (PyTorch)

> Automated emotion recognition from facial images — a 6-class problem with severe class imbalance — built from scratch in PyTorch with full diagnostic analysis of what the model fails to learn and why.

## The Problem

Six-class classification across facial expressions: Happy, Sad, Fear, Pain, Anger, Disgust. Beyond the technical challenge, this task exposes a fundamental constraint of deep learning under data scarcity: without sufficient labelled examples per class, even well-designed architectures underfit. The dataset (Kaggle Sentiment/Emotion Images) is severely imbalanced across categories, making minority class recall the key diagnostic metric.

## Methodology

Custom `EmotionCNN` in PyTorch: `Conv2D block 1 + MaxPool + Dropout(0.2) → Conv2D block 2 + MaxPool + Dropout(0.3) → Conv2D block 3 + MaxPool + Dropout(0.4) → Flatten → Dense(256, ReLU) + Dropout(0.5) → Dense(128, ReLU) → Dense(6, softmax)`. Progressive dropout scaling (0.2 → 0.5) applies increasing regularisation as the feature map narrows. Class imbalance addressed via `WeightedRandomSampler` (oversampling minority classes) and per-class loss weights. Optimisers tested: Adam, SGD. Scheduler: ReduceLROnPlateau. Loss: cross-entropy with per-class weighting.

## Results

| Metric | Value |
|--------|-------|
| Baseline (random) | ~16.7% (1/6 classes) |
| Validation accuracy | ~25% |

The model learns above random but does not achieve reliable per-class discrimination. Precision and recall on minority emotion classes (Fear, Disgust) remain weak. Root causes: (1) data scarcity per class — insufficient samples for rare emotions even with oversampling; (2) task difficulty — subtle facial expressions require fine-grained spatial features a shallow custom CNN cannot reliably extract without pre-training; (3) architectural ceiling — a custom CNN trained from scratch on a small dataset is systematically outperformed by a fine-tuned ResNet or EfficientNet backbone.

## Key Takeaway

Demonstrates honest diagnostic practice — documenting failure modes with rigorous root-cause analysis rather than reporting inflated metrics. Identifying that the architectural ceiling is the binding constraint, not the training procedure, is the engineering insight that justifies transfer learning in the follow-up approach.

## Files

```
a3_new/
├── a3_new.ipynb          # Full training, evaluation, and diagnostic notebook
└── README.md
```

Dataset: Kaggle Sentiment/Emotion Images. Not included in repo. No large model files generated due to constrained performance.
