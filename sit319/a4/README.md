# A4 — DistilGPT-2 Fine-Tuning on UNDRIP Parliamentary Documents

> Generic language models hallucinate when prompted for Australian Indigenous policy analysis — this project fine-tunes DistilGPT-2 on UNDRIP parliamentary inquiry documents, demonstrating domain adaptation and parameter-efficient fine-tuning on specialised government text.

## The Problem

Australian parliamentary language operates within a dense domain of procedural conventions, legislative terminology, and policy frameworks. DistilGPT-2, trained on general web text, produces fluent but incoherent outputs when prompted for policy analysis — misusing terminology, generating non-existent legislation, and missing bureaucratic register entirely. Domain adaptation via fine-tuning on primary source documents (UNDRIP inquiry reports, Indigenous Economic Self-Determination reports) directly addresses this gap.

## Methodology

Dataset: 3,528 train / 392 validation lines from Australian parliamentary inquiry documents covering UNDRIP and Indigenous Economic Self-Determination. Two fine-tuning strategies compared against a frozen baseline. Full fine-tune: all 81.9M parameters updated, 3 epochs, Adam (lr=5e-5), batch size 2, ~17 min training. LoRA fine-tune: rank r=8, alpha=16, target module `c_attn`, 147K trainable parameters (0.18% of model), ~5.6 min training.

## Results

| Method | Perplexity | Train Time | Trainable Params |
|--------|-----------|------------|-----------------|
| Baseline (no fine-tuning) | 56.85 | — | 81.9M |
| **Full Fine-Tune** | **20.35** | ~17 min | 81.9M (100%) |
| LoRA (r=8) | 46.75 | ~5.6 min | 147K (0.18%) |

Full fine-tune perplexity reduction: 64% vs baseline. Full fine-tune eval set perplexity: 27.96. Qualitative improvement is substantial: the fine-tuned model generates structured committee recommendations ("The Committee recommends..."), uses FPIC correctly in context, and maintains bureaucratic register across multi-sentence outputs.

## Key Takeaway

Demonstrates the parameter efficiency trade-off in LLM adaptation — LoRA achieves meaningful domain adaptation at 0.18% of the parameter budget and one-third of the training time, while full fine-tuning sets the performance ceiling. The perplexity gap (46.75 vs 20.35) quantifies the cost of the efficiency constraint on a small specialised corpus.

## Files

```
a4/
├── a4.ipynb              # Baseline, full fine-tune, LoRA, qualitative evaluation
└── README.md
```

`model.safetensors` files (5 × 312.5 MB each) excluded from repo. Fine-tuned models to be hosted on HuggingFace Hub.
