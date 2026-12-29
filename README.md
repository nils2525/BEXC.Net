# BEXC.Net

Public BEXC spot market data for .NET 10, built on CryptoExchange.Net. This client makes anonymous public requests. It has no account or trading operations.

## Public API

The [BEXC API documentation](https://bexc.io/api-docs) and [spot collection](https://bexc.io/data/spot.json?v=v3) describe the public requests. REST uses [api.bexc.io](https://api.bexc.io/api/v1/time). The [spot terminal](https://bexc.io/exchange/BTC-USDT) uses the documented WebSocket host with additional options.

| Client operation | Request | Result |
| --- | --- | --- |
| `GetCurrenciesAsync` | `GET /api/v1/currencies` | Currency codes, transfer limits and networks. Contract addresses are unavailable. |
| `GetMarketsAsync` | `GET /api/v1/markets` | Trading status, price and base quantity increments, base quantity limits and fees. |
| `GetServerTimeAsync` | `GET /api/v1/time` | Unix time in milliseconds. |
| `GetOrderBookAsync` | `GET /api/v1/orderbook/{symbol}?depth=1` | Current best prices and quantities. A side can be empty. |
| `SubscribeToTickerUpdatesAsync` | `{"action":"subscribe","channel":"tickers"}` | One full snapshot followed by changed rows. Prices, signed 24-hour percentage changes and volumes have no exchange timestamp. |
| `SubscribeToTradeUpdatesAsync` | `{"action":"subscribe","symbol":"BTC_USDT"}` | Executions for a single pair with UTC time, price, base quantity and taker side. |

## Streaming constraints

Both feeds share `wss://engine-v3.bexc.io/ws?lean=1&book=delta`. The query parameters, compact ticker format and `tickers` channel follow the website and may change independently of the documented API. The client handles UTF-8 text and raw DEFLATE binary messages.

A subscription has no request id. The first full ticker message initializes subscribers and confirms that stream. A pair subscription is confirmed by its own initial book snapshot, so even quiet pairs can connect. Only `trade_update` represents an execution. Some books stopped updating while the REST quotes moved, so this client exposes only on-demand REST quotes.

The client uses WebSocket ping and pong frames for keepalive. It paces public REST calls at ten per second per host, new connections at one per second per host, and outgoing socket messages at eight per second per connection. These are client settings. Public handshake responses did not advertise a remaining budget.

The engine accepted 30 pairs plus the ticker channel on one connection during testing on 2026-12-29. It returned HTTP 429 on the 11th concurrent public connection from the test route, including when handshakes were eight seconds apart. The client defaults to ten sockets and fails further subscriptions locally at capacity. This limit is per client and cannot account for other clients sharing a route. Configure `BexcSocketOptions.MaxSocketConnections` according to the agreed venue quota. Following every one of the 617 observed pairs concurrently requires 21 sockets.

## Build

Run `dotnet build BEXC.Net/BEXC.Net.csproj` from the repository root. The standalone build uses CryptoExchange.Net 13.10.0 from NuGet. The CryptoTrader checkout substitutes its pinned source project.
