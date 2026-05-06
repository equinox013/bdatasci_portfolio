# SIT319 — Deep Learning

> From tabular classifiers to transformer fine-tuning: a full-stack survey of modern deep learning architectures.

## Overview

This unit covers the complete arc of applied deep learning — feedforward networks on structured clinical data, convolutional architectures for image classification, and parameter-efficient fine-tuning of pre-trained transformer language models. Work spans both Keras (TensorFlow backend) and PyTorch, treating them as complementary tools rather than competing frameworks.

Each assessment addresses a real-world problem where model behaviour has genuine consequences: misdiagnosed appendicitis, undetected cardiac arrhythmia, recycling contamination, emotion recognition under data scarcity, and domain adaptation of language models for policy analysis.

## Assessments

| Folder | Description |
|--------|-------------|
| [`a2/`](a2/) | Feedforward NN regularisation comparison on paediatric appendicitis data — L2 (λ=0.001): Val AUC 0.951 |
| [`a2_new/`](a2_new/) | 5-class ECG arrhythmia classification on MIT-BIH — regularised model: 98.7% val accuracy |
| [`a3/`](a3/) | 10-class waste image classification via transfer learning — 3 iterative model artifacts |
| [`a3_new/`](a3_new/) | Custom PyTorch EmotionCNN for 6-class facial emotion recognition — honest failure analysis |
| [`a4/`](a4/) | DistilGPT-2 fine-tuning on UNDRIP parliamentary documents — perplexity 56.85 → 20.35 (64% reduction) |
| [`a4_new/`](a4_new/) | DistilGPT-2 fine-tuning on arXiv abstracts — full fine-tune vs LoRA (r=8, 0.72% params) |

## Tech Stack

`Keras` `PyTorch` `HuggingFace Transformers` `PEFT (LoRA)` `scikit-learn` `imbalanced-learn` `UMAP` `Matplotlib` `TensorBoard` `Python 3`
