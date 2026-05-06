# 7.2HD — Transformer Encoder for Mental Health Text Classification
> Built from scratch in raw PyTorch — no HuggingFace, no pre-built attention modules.

## The Problem

Clinical NLP models trained on general-domain corpora routinely fail on mental health language. Depression presents as hedged, low-affect prose. Suicidal ideation rarely announces itself with clinical vocabulary. Anxiety manifests in syntactic patterns, not keywords. Deploying a general-purpose pre-trained model on this domain without architectural understanding is not a solution — it is a deferred problem. This assessment builds a complete Transformer encoder from first principles to classify mental health statements across multiple status categories.

## Methodology

**Text preprocessing pipeline**
- Lowercase normalisation and punctuation removal
- NLTK word tokenisation with English stopword removal
- Special token injection: `<pad>`, `<unk>`, `<sos>`, `<eos>`
- Vocabulary construction via frequency count (`collections.Counter`)
- Padding and truncation to `max_len=128`

**Neural architecture (all custom `nn.Module` subclasses)**
- Token embedding: learnable lookup table, `vocab_size → d_model=128`
- Positional encoding: fixed sine/cosine vectors — `PE(pos,2i) = sin(pos/10000^(2i/d_model))`
- 2x Encoder blocks: Multi-Head Self-Attention (8 heads, d_k=16) → Add & LayerNorm → Feed-Forward (128→512→128) → Add & LayerNorm
- [CLS] token aggregation: position 0 output from final encoder block feeds the classification head

**Key hyperparameters:** d_model=128, n_heads=8, d_ff=512, n_layers=2, max_len=128, dropout=0.1

**Dataset:** labelled mental health statements; 80/20 stratified train/test split (`StratifiedShuffleSplit`)

## Results

| Metric | Value |
|--------|-------|
| Macro-averaged F1 | **0.70** |
| ROC-AUC (multi-class, OvR) | **0.956** |

## Key Takeaway

ROC-AUC of 0.956 on a multi-class mental health classification task — trained from scratch with no pre-trained representations — confirms the custom attention mechanism captures meaningful semantic structure. Building a Transformer from scratch requires resolving every architectural ambiguity that `AutoModel.from_pretrained()` hides: additive positional encoding, scale-invariant d_k, residual connections for gradient flow, [CLS] aggregation over mean-pooling, and Layer Normalisation for variable-length sequences. This is a ground-up implementation that demonstrates architectural understanding at the level required to adapt and debug Transformer-based systems in production.

## Files

| File | Description |
|------|-------------|
| `*.ipynb` | Full implementation: preprocessing, architecture, training, and evaluation |

### Setup

```bash
pip install torch nltk scikit-learn matplotlib
python -c "import nltk; nltk.download('punkt'); nltk.download('stopwords')"
```

Place the dataset CSV in the working directory before running. All model components are defined inline — no external module imports required beyond the standard stack above.
