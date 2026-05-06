# A4 (New) — DistilGPT-2 Fine-Tuning on arXiv Scientific Abstracts

> Can an 82M-parameter model learn to write like a researcher? This project fine-tunes DistilGPT-2 on 136,238 arXiv abstracts, directly comparing full fine-tuning against LoRA at 0.72% of the parameter budget.

## The Problem

Scientific abstract generation requires precise vocabulary, structured argument form (motivation → method → result), and field-specific terminology. Baseline DistilGPT-2 produces severe repetition loops and incoherent sentence structure when prompted with research context. Fine-tuning on 136,238 arXiv abstracts closes this gap — and the scale of the corpus makes the LoRA vs full fine-tune comparison more meaningful than on a small domain corpus.

## Methodology

Dataset: 136,238 arXiv abstracts split 85/15 (train ~115,800 / val ~20,438). Full fine-tune: all 81.9M parameters updated, 1 epoch, Adam (lr=5e-5), batch size 2 with gradient accumulation steps 4 (effective batch size 8), ~17 min. LoRA fine-tune: rank r=8, target modules c_attn, c_proj, c_fc; 589K trainable parameters (0.72% of model), ~11.4 min. Evaluation: perplexity, ROUGE-1, and BLEU measured for full fine-tune; perplexity and inference latency for LoRA.

## Results

| Method | Perplexity | ROUGE-1 | BLEU | Train Time | Trainable Params |
|--------|-----------|---------|------|------------|-----------------|
| Baseline | 60.12 | 0.1653 | 0.0 | — | 81.9M |
| **Full Fine-Tune** | **23.75** | **0.1931** | **0.0305** | ~17 min | 81.9M (100%) |
| LoRA (r=8) | 38.98 | — | — | ~11.4 min | 589K (0.72%) |

LoRA inference latency: 1.552s vs 1.077s for full fine-tune — a 44% overhead from un-merged adapters. Targeting three modules (c_attn, c_proj, c_fc) vs c_attn only in a4 gives LoRA more expressive capacity — 589K vs 147K trainable params — resulting in a substantially lower perplexity than the single-module approach.

## Key Takeaway

Demonstrates that one epoch over 136,238 examples is sufficient to break repetition patterns and establish scientific sentence structure. The 44% LoRA inference latency overhead is a production-relevant finding — adapter merging before deployment eliminates this cost. The expanded LoRA target module strategy meaningfully closes the performance gap with full fine-tuning at comparable training time.

## Files

```
a4_new/
├── a4_new.ipynb          # Baseline, full fine-tune, LoRA, ROUGE/BLEU evaluation
└── README.md
```

`model.safetensors` files and `arxiv_abstracts.csv` (149.3 MB) excluded from repo. Models to be hosted on HuggingFace Hub.
