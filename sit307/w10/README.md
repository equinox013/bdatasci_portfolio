# W10 — Deep Learning: MLP Width, Depth & Double Descent on MNIST
> Empirical reproduction of double descent — the classical bias-variance trade-off is incomplete under modern overparameterisation.

## The Problem

Neural network design involves two deceptively simple questions: how many layers, and how many neurons per layer? Classical ML theory predicts a U-shaped bias-variance trade-off — add too much capacity and the model overfits. Modern deep learning empirically violates this prediction through double descent: accuracy degrades past a critical model size, then recovers as overparameterisation increases further. This experiment tests both questions on MNIST digit classification.

## Methodology

Three controlled experiments on MNIST (60,000 train / 10,000 test, 784 features, 10 classes):

- **Experiment 1 — Depth (fixed width):** tested 2, 4, 6, 8, and 10 hidden layers
- **Experiment 2 — Width (fixed depth):** tested 50, 100, 150, and 200 neurons per hidden layer
- **Experiment 3 — Double descent:** swept hidden layer size from 50 to 950 neurons to locate the interpolation threshold and overparameterised recovery

## Results

| Finding | Result |
|---------|--------|
| Optimal depth (MNIST) | 2 layers — 97.78% |
| Optimal width (MNIST) | 200 neurons — 97.92% |
| Double descent peak 1 | 250 neurons — 98.23% |
| Double descent recovery | 750 neurons — 98.30% |
| Width vs depth | Width outperforms depth for MNIST |

**Double descent sweep**

| Hidden Size | Test Accuracy | Note |
|-------------|--------------|-------|
| 250 | **98.23%** | First peak |
| 650 | lower | Interpolation threshold — classic overfitting dip |
| 750 | 98.30% | Recovery into overparameterised regime |

## Key Takeaway

The accuracy dip at 650 neurons marks the interpolation threshold — the point where model capacity is just large enough to memorise training data but not large enough for implicit regularisation to dominate. Pushing past this threshold recovers and exceeds the pre-dip performance, consistent with Belkin et al. (2019) and challenging the classical bias-variance framing.

## Files

| File | Description |
|------|-------------|
| `w10_deep_learning.ipynb` | Full MLP experiments — depth, width, and double descent sweeps |
