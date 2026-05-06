# SIT343 — Feature Generation & Engineering

> A model is only as good as its inputs — this unit covers the complete feature engineering pipeline, from systematic subset selection and statistical transformations through to spatial and temporal feature extraction from raw video data.

## Overview

SIT343 treats feature engineering as a first-class discipline, not a preprocessing afterthought. The unit spans exhaustive feature subset enumeration, filter and wrapper selection methods, power transforms for distributional correction, permutation-based importance ranking, and computer vision feature pipelines applied to video action recognition and face recognition. The progression mirrors a real engineering workflow: identify which raw features matter, fix distributional problems, then extend the pipeline to unstructured data where features must be constructed from scratch.

## Assessments

| Folder | Description |
|--------|-------------|
| [`activeclass3/`](activeclass3/) | Exhaustive 2-feature pair enumeration on Iris — empirical ranking of all C(4,2)=6 combinations via RandomForestClassifier |
| [`activeclass5/`](activeclass5/) | Box-Cox power transformation + permutation importance on Online News Popularity and Breast Cancer datasets |
| [`activeclass7/`](activeclass7/) | Video + face feature engineering — HOG, dense optical flow (Farneback), Canny edge density, PCA whitening, SVM-RBF |

## Tech Stack

`Python 3` `scikit-learn` `OpenCV` `NumPy` `Pandas` `Matplotlib` `SciPy`
