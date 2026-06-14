# 📈 LudoMarket

> A lightweight .NET background service that watches **[Polymarket](https://polymarket.com)** prediction markets in real time and fires **Telegram alerts** when prices move sharply.

LudoMarket discovers markets through Polymarket's **Gamma API**, subscribes to live trades over the **CLOB WebSocket**, and tracks each outcome's price across multiple time windows. When a price jumps more than your configured threshold within a window, you get a neatly formatted Telegram message. 🚨

---

## ✨ Features

- 🔎 **Market discovery** — pulls active events for the categories you care about (politics, crypto, finance, …) via the Gamma REST API.
- ⚡ **Real-time prices** — subscribes to the Polymarket CLOB WebSocket and processes `last_trade_price` events with backpressure handling.
- 📊 **Multi-window thresholds** — detects moves over 30s / 1m / 5m / 15m / 30m / 1h (fully configurable).
- ⏳ **Per-event cooldown** — avoids alert spam by muting an event for a configurable period after it fires.
- 💬 **Telegram notifications** — rich, Markdown-formatted alerts with a direct link to the market.
- 🔁 **Resilient** — automatic WebSocket reconnection and Polly-based HTTP retries.

---

## 📁 Project layout

```
Host/
├─ Program.cs                     # Composition root & DI wiring
├─ Polymarket/
│  ├─ Gamma/                      # Refit client + REST contracts (market discovery)
│  ├─ Clob/                       # WebSocket client + message contracts (live trades)
│  ├─ Alerts/                     # Price tracking, thresholds, in-memory state store
│  ├─ Services/                   # MarketWatcherService (the background worker)
│  └─ PolymarketSettings.cs
├─ Telegram/                      # Telegram notification service + settings
├─ appsettings.json               # Committed config WITH placeholders (no secrets)
└─ appsettings.Development.json   # Your local secrets — git-ignored 🔒
```

---

## ⚙️ Configuration

All configuration lives under standard ASP.NET Core config sections. The committed
[`Host/appsettings.json`](Host/appsettings.json) holds **non-secret** settings (categories, thresholds)
and **placeholders** for the Telegram credentials.

> 🔒 **Never put real secrets in `appsettings.json`.** It is committed to the repo.
> Environment-specific files (`appsettings.*.json`) and `.env` are git-ignored.

### Telegram credentials

You need a bot token and a chat ID:

1. Create a bot with **[@BotFather](https://t.me/BotFather)** to get a `BotToken`.
2. Add the bot to your group/channel and grab the `ChatId` (e.g. via [@RawDataBot](https://t.me/RawDataBot)).

Provide them in **any one** of these ways:

**Option A — local dev file (git-ignored):** put them in `Host/appsettings.Development.json`:

```json
{
  "Telegram": {
    "BotToken": "123456:your-real-token",
    "ChatId": "-1001234567890",
    "Enabled": true
  }
}
```

**Option B — environment variables / `.env`** (note the double underscore `__`):

```dotenv
Telegram__BotToken=123456:your-real-token
Telegram__ChatId=-1001234567890
Telegram__Enabled=true
```

### Markets & alert thresholds

Edit the `Polymarket` and `Alerts` sections in [`Host/appsettings.json`](Host/appsettings.json):

```json
"Alerts": {
  "Thresholds": [
    { "Window": "00:00:30", "PercentageChange": 5.0 },
    { "Window": "00:05:00", "PercentageChange": 8.0 }
  ],
  "EventCooldown": "00:15:00"
},
"Polymarket": {
  "Categories": [
    { "Slug": "politics" },
    { "Slug": "crypto", "ExcludeSlugs": [ "recurring", "crypto-prices" ] }
  ],
  "ReconnectDelay": "00:00:05"
}
```

- **`Window`** — the look-back period (`hh:mm:ss`).
- **`PercentageChange`** — absolute move in probability points that triggers an alert (Polymarket prices are 0–1, so `5.0` ≈ a 0.05 move).
- **`Categories`** — Polymarket tag slugs to watch, with optional `ExcludeSlugs`.

---

## 🚀 Running locally

**Prerequisites:** [.NET 10 SDK](https://dotnet.microsoft.com/download)

```bash
# from the repo root
dotnet run --project Host
```

With `ASPNETCORE_ENVIRONMENT=Development` (the default for the launch profiles), your
`appsettings.Development.json` is picked up automatically. On startup you should get a
"🚀 Started tracking prices!" message in Telegram.

---

## 🐳 Running with Docker

```bash
# Build the image (from the repo root)
docker build -t ludomarket .

# Run it, passing Telegram credentials as env vars
docker run --rm \
  -e Telegram__BotToken=123456:your-real-token \
  -e Telegram__ChatId=-1001234567890 \
  -e Telegram__Enabled=true \
  ludomarket
```

You can also keep them in a `.env` file and pass `--env-file .env`.