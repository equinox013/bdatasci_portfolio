# A3 — Waste Image Classification (Transfer Learning)

> Recycling contamination costs Australia an estimated $400M annually — this project trains a transfer learning-based waste classifier to reduce sorting error at the point of disposal.

## The Problem

10-class image classification across waste disposal categories (cardboard, glass, metal, paper, plastic, trash, and others). The target application is automated sorting assistance — a model deployable in a mobile app or smart bin interface to guide disposal decisions in real time. The challenge is building a generalisable classifier across visually diverse waste categories without a massive labelled dataset.

## Methodology

Transfer learning backbone (frozen pretrained CNN) with a custom classification head: `GlobalAveragePooling2D → Dense(256, ReLU) → Dropout(0.3) → Dense(128, ReLU) → Dropout(0.3) → Dense(10, softmax)`. Freezing the backbone during initial training isolates the classifier head, allowing ImageNet-learned spatial features to transfer to waste object recognition without catastrophic forgetting. Training config: Adam optimiser, categorical cross-entropy, data augmentation (random horizontal flips, rotations, zooms). Three model iterations developed, each extending or modifying the architecture, tracked as versioned `.h5` artifacts.

## Results

| Artifact | Size | Description |
|----------|------|-------------|
| `waste_classifier_model.h5` | 9.1 MB | Initial architecture |
| `waste_classifier_model_2.h5` | 9.1 MB | Second iteration |
| `waste_classifier_model_3.h5` | 30.4 MB | Final, expanded architecture |

The size jump to 30.4 MB in the third iteration reflects increased classifier head capacity or unfreezing of backbone layers for fine-tuning.

## Key Takeaway

Demonstrates a complete transfer learning workflow — base selection, freezing, head training, iterative refinement — with version-controlled model artifacts ready for deployment. The iterative architecture scaling approach, with clear artifact provenance at each version, reflects production-grade model development practice.

## Files

```
a3/
├── a3.ipynb                          # Training notebook
├── waste_classifier_model.h5         # v1 model (Git LFS, 9.1 MB)
├── waste_classifier_model_2.h5       # v2 model (Git LFS, 9.1 MB)
├── waste_classifier_model_3.h5       # v3 model (Git LFS, 30.4 MB)
└── README.md
```

Model `.h5` files tracked via Git LFS. Dataset not included in repo.
