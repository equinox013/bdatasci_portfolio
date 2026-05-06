# 1.3P — NHANES Body Measurement Analysis
> Applies BMI computation, Pearson/Spearman correlation, and demographic comparison to real CDC survey data.

## The Problem

Population-level body measurement data from the CDC's National Health and Nutrition Examination Survey (NHANES) allows real analysis of BMI distribution and the relationships between physical measurements across adult demographics. The core question: does BMI, weight, and height correlate in expected ways, and how do distributions differ between males and females?

## Methodology

- **Dataset:** NHANES adult body measurements split into male and female CSVs; variables include height (cm), weight (kg), and derived BMI
- **BMI computation:** matrix operation across all records — `weight / (height/100)²`
- **Data cleaning:** removal of physiologically implausible outliers (height < 100 cm, weight > 300 kg flagged for inspection)
- **Statistical analysis:** descriptive stats (mean, std, quartiles) by sex; Pearson correlation for linear relationship strength; Spearman correlation for rank-based robustness to non-normality — both computed for weight–BMI and height–weight pairs
- **Visualisation:** BMI distribution histograms by sex; side-by-side box plots (male vs. female) for BMI, weight, height; scatter matrix for pairwise relationships

## Results

| Metric | Female | Male |
|--------|--------|------|
| Mean BMI | 30.10 | 29.14 |
| BMI Std Dev | ~7.5 | ~6.2 |

- Weight–BMI: strong positive correlation (Pearson r > 0.85 both sexes) — weight is the dominant driver of BMI
- Height–Weight: weak correlation (r < 0.3) — height explains little of weight variance in this population
- Height–BMI: near-zero or slightly negative — taller individuals do not systematically have higher BMIs

## Key Takeaway

The weak height–weight correlation undermines the naive assumption that taller people are heavier. For clinical screening, BMI's height-normalisation is doing meaningful work — but the strong weight–BMI correlation also shows that BMI is largely a proxy for weight, not a true body-composition measure. This analysis surfaces the metric's practical limits using population data, not just theoretical critique.

## Files

| File | Description |
|------|-------------|
| `1.3P.ipynb` | Main notebook — BMI computation, correlation analysis, visualisation |
| `data/NHANES_male.csv` | Adult male body measurements |
| `data/NHANES_female.csv` | Adult female body measurements |
