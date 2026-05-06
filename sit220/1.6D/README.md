# 1.6D — NYC Flights Relational Database
> Implements the full 5-table nycflights13 schema in SQLite and replicates 16 queries in both SQL and Pandas.

## The Problem

Most real-world data does not arrive as a single flat table. The `nycflights13` dataset models a realistic operational schema: five related tables, each with its own grain, joined on foreign keys. Answering questions about flight performance, airline fleets, or weather-delay relationships requires understanding relational structure — not just DataFrame operations.

## Methodology

- **Dataset:** `nycflights13` — five tables: `flights` (336,776 records), `airlines` (16), `airports` (1,458), `planes` (3,322), `weather` (26,115)
- **Implementation:** SQLite database constructed from CSVs using Python `sqlite3`; 16 queries written in SQL then replicated line-for-line in Pandas
- **Query types covered:** `JOIN` (inner, left), `GROUP BY` / `HAVING`, `COUNT` / `AVG` / `MAX`, `DISTINCT`, subqueries, filtered aggregations
- **Query categories:** fleet analysis (manufacturer counts, engine type distribution); delay analysis (average departure delay by carrier and origin airport); temporal patterns (busiest months, hourly departure distributions); weather correlation (joins between flights and weather on origin + time key)

## Results

| Finding | Value |
|---------|-------|
| Largest fleet manufacturer | Boeing — 1,630 registered planes |
| Most prevalent engine type | Turbo-fan |
| Busiest origin airports | JFK / EWR / LGA (full breakdown in notebook) |
| SQL vs. Pandas parity | All 16 queries produce identical output — confirmed by direct DataFrame comparison |

## Key Takeaway

The ability to write a `JOIN` with a `HAVING` filter in SQL, then reproduce the same logic via `merge` + `groupby` + boolean indexing in Pandas, demonstrates understanding of the underlying operation — not just the syntax of one tool. This matters in any analytics or data engineering role where production data lives in a warehouse, not a CSV.

## Files

| File | Description |
|------|-------------|
| `1.6D.ipynb` | Main notebook — SQLite setup, all 16 queries in SQL and Pandas |
| `data/` | Directory for CSV source files (not included — see nycflights13 package) |
