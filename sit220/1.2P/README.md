# 1.2P — BTC-USD Price Analysis (2023)
> Extracts a clean statistical summary and quarterly decomposition from a full year of Bitcoin daily closing prices.

## The Problem

Cryptocurrency markets are high-variance, non-stationary environments. Understanding the statistical shape of a full year's price action — not just the peaks — is the first step toward any meaningful modelling or risk assessment. A single annual summary obscures the cyclical structure that quarterly decomposition can reveal.

## Methodology

- **Dataset:** BTC-USD daily closing prices, 1 Jan 2023 – 31 Dec 2023 (365 data points); source: Yahoo Finance
- **Statistical aggregation (NumPy):** annual and quarterly mean, median, standard deviation; Q1/Q3 quartiles and IQR; min/max with date attribution
- **Visualisation:** quarterly time-series line plots — one subplot per quarter — with annotations for quarterly mean and notable price events; consistent axis scaling across quarters for valid visual comparison

## Results

| Metric | Value |
|--------|-------|
| Annual mean | ~$28,000 |
| Q3 mean | $28,091 |
| Annual max (Nov 24) | $44,166 |
| Annual min | ~$16,500 (early Jan) |

Q3 2023 was the most statistically stable quarter (lowest intra-quarter IQR). Q4 showed the sharpest directional move, with the Nov 24 peak representing a ~168% gain from the January low.

## Key Takeaway

A quarterly decomposition separates cyclical structure from noise better than a single annual summary statistic. The IQR-based analysis avoids distortion from a single price spike — a practical demonstration of why robust statistics matter before modelling financial time series.

## Files

| File | Description |
|------|-------------|
| `1.2P.ipynb` | Main notebook — data loading, NumPy stats, quarterly visualisation |
| `data/BTC-USD.csv` | Raw daily closing price data (365 rows) |
