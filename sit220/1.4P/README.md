# 1.4P — NYC Weather Data Analysis (2013)
> Transforms 13,000+ hourly imperial-unit meteorological records into a clean, SI-unit dataset with monthly and seasonal aggregations.

## The Problem

Raw meteorological data arrives in imperial units, at hourly resolution, across a full year — with missing values, inconsistent timestamps, and measurements that mean nothing without unit context. Making this data analysis-ready requires systematic transformation before any pattern can be extracted.

## Methodology

- **Dataset:** NYC hourly weather records, 2013; variables: temperature (°F), wind speed (mph), atmospheric pressure (inHg), precipitation (inches); source: NOAA via `nycflights13`
- **Unit conversion (Imperial → SI):**
  - Temperature: `(°F − 32) × 5/9` → °C
  - Wind speed: `mph × 0.44704` → m/s
  - Pressure: `inHg × 33.8639` → hPa
  - Precipitation: `inches × 25.4` → mm
- **Aggregation (Pandas):** `groupby` on month and hour-of-day; monthly mean, max, and min for all variables; extreme event identification with date attribution
- **Visualisation:** monthly time-series for temperature and wind speed; hourly average plots showing diurnal patterns; precipitation event distribution

## Results

| Finding | Value |
|---------|-------|
| Peak wind speed | 11.3 m/s (November 24) |
| Temperature range | Approximately −10°C (Jan) to 32°C (Jul) |
| Seasonal pattern | Clear sinusoidal temperature curve; wind peaks in autumn/winter |

The November 24 wind peak aligns with a documented storm event in the NYC region. Diurnal temperature variation is most pronounced in summer months.

## Key Takeaway

Hourly resolution matters: daily aggregation masks intra-day extremes relevant to operational decisions such as flight delays or infrastructure stress. The unit conversion step is a precondition for any cross-dataset comparison with international sources — demonstrating the difference between data that is technically present and data that is actually usable.

## Files

| File | Description |
|------|-------------|
| `1.4P.ipynb` | Main notebook — loading, unit conversion, aggregation, time-series plots |
| `data/weather.csv` | Hourly NYC weather records (2013) |
