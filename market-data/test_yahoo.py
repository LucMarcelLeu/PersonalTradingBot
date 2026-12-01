import json
import yfinance as yf

ticker = yf.Ticker("VOO")

data = ticker.history(
    period="5d",
    interval="1d",
    auto_adjust=False,
    actions=True,
    repair=False
)

records = []

for date, row in data.iterrows():
    records.append({
        "date": date.date().isoformat(),
        "open": float(row["Open"]),
        "high": float(row["High"]),
        "low": float(row["Low"]),
        "close": float(row["Close"]),
        "adjustedClose": float(row["Adj Close"]),
        "volume": int(row["Volume"]),
        "dividends": float(row["Dividends"]),
        "stockSplits": float(row["Stock Splits"])
    })

print(json.dumps(records, indent=2))