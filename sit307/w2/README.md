# W2 — Urban Air Quality: Data Cleaning & EDA
> Principled preprocessing of 386k sensor records — before modelling can happen, data must be trustworthy.

## The Problem

Melbourne operates a city-wide network of microclimate sensors tracking air quality, temperature, and humidity in real time. The raw telemetry is messy — sensors drop readings, coordinates arrive as a single string, and the scale of the dataset (386,040 records) means naive imputation choices propagate errors at scale.

## Methodology

- **Missing value analysis:** profiled missingness per column before imputation; strategy was skewness-driven — median imputation for skewed distributions, mean imputation for near-symmetric ones
- **Feature engineering:** parsed the combined `LatLong` field into separate `Latitude` and `Longitude` numeric columns for downstream spatial analysis
- **Scaling:** Min-Max normalisation to bring all numeric features onto [0, 1]
- **Correlation analysis:** Pearson correlation matrix across all 16 variables

## Results

| Variable Pair | Pearson r |
|---------------|-----------|
| PM2.5 / PM10  | 0.05      |

## Key Takeaway

The near-zero PM2.5–PM10 correlation is the most analytically interesting result — in most urban air quality studies these two metrics track closely. The divergence suggests either sensor-level noise or fundamentally different particle size distributions at these monitoring sites, and demonstrates the importance of reading correlation results critically against domain expectations.

## Files

| File | Description |
|------|-------------|
| `w2_eda.ipynb` | Full cleaning and EDA notebook |

> **Data note:** `microclimate-sensors-data.csv` (62.5 MB) is excluded from version control.
