# 1.1P — BMI Calculator
> Implements BMI computation and WHO classification from scratch on synthetic data, with colour-coded visualisation.

## The Problem

Body Mass Index is a widely used clinical screening metric despite well-documented limitations — it ignores body composition, age, and sex-based variation. Before working with real survey data, this assessment builds the computation from primitives: implement the formula, classify outputs by WHO category, and surface the distribution visually.

## Methodology

- **Dataset:** Synthetic — 5 individuals with manually defined heights (m) and weights (kg)
- **Computation:** BMI calculated as `weight / height²`
- **Classification:** Python `match/case` (3.10+) across WHO categories: Underweight, Normal, Overweight, Obese
- **Visualisation:** Matplotlib horizontal bar chart with bars colour-coded by BMI category; reference lines at thresholds 18.5, 25.0, and 30.0

## Results

BMI distribution visualised across 5 subjects. Each subject's bar maps directly to a WHO classification, making category boundaries immediately legible without a separate legend lookup.

## Key Takeaway

Building BMI classification from primitives — before touching Pandas or NumPy — demonstrates understanding of the formula's mechanics and its categorical interpretation. The `match/case` pattern establishes a reusable classification structure applicable to real population data at scale.

## Files

| File | Description |
|------|-------------|
| `1.1P.ipynb` | Main notebook — synthetic data, BMI logic, categorisation, chart |
