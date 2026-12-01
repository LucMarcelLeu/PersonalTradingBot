import json
import sys
import logging
from datetime import date, timedelta

import yfinance as yf

logging.basicConfig(level=logging.ERROR)

for logger_name in ("yfinance", "yfinance.base", "yfinance.scrapers.history"):
    logging.getLogger(logger_name).setLevel(logging.CRITICAL)

def get_daily_prices(symbol: str, start: date, end: date):
    ticker = yf.Ticker(symbol)

    # yfinance behandelt das Enddatum exklusiv.
    end_exclusive = end + timedelta(days=1)

    data = ticker.history(
        start=start.isoformat(),
        end=end_exclusive.isoformat(),
        interval="1d",
        auto_adjust=True,
        actions=True,
        repair=False
    )

    if data.empty:
        return []

    records = []

    for timestamp, row in data.iterrows():
        records.append({
            "date": timestamp.date().isoformat(),
            "open": round(float(row["Open"]), 6),
            "high": round(float(row["High"]), 6),
            "low": round(float(row["Low"]), 6),
            "close": round(float(row["Close"]), 6),
            "adjustedClose": round(float(row["Close"]), 6),
            "volume": int(row["Volume"]),
            "dividends": float(row["Dividends"]),
            "stockSplits": float(row["Stock Splits"])
        })

    return records


if __name__ == "__main__":
    if len(sys.argv) != 4:
        print(
            "Usage: python yahoo_finance.py SYMBOL START_DATE END_DATE",
            file=sys.stderr
        )
        sys.exit(1)

    symbol = sys.argv[1]

    try:
        start = date.fromisoformat(sys.argv[2])
        end = date.fromisoformat(sys.argv[3])

        if start > end:
            raise ValueError("Start date must not be after end date.")

        prices = get_daily_prices(symbol, start, end)
        print(json.dumps(prices))

    except Exception as exc:
        print(str(exc), file=sys.stderr)
        sys.exit(1)
