# History (English)

## 2023-10-11
- Migrated to .NET MAUI 7.0.96 and refreshed toolkits (CommunityToolkit.Maui 5.2.0, CommunityToolkit.Mvvm 8.2.0).
- Enriched the Minimal API with TypedResults, validation, OutputCache, RateLimiter, and dedicated detail CRUD `/invoices/{invoiceId}/details`.
- Hardened the in-memory repository to handle line CRUD, preserve timestamps, and automatically recalculate totals.
- Strengthened the Blazor editor (client validation + error messaging) and synchronized multilingual documentation/portfolio.

## 2022-11-08
- Upgraded BillingSuite to .NET 7 / MAUI 7.0.49 with CommunityToolkit.Maui 2.0.0 and CommunityToolkit.Mvvm 8.0.0.
- Extracted the shared core into `BillingSuite.Domain` (models, sample data, in-memory repository).
- Added companion projects: Minimal API backend, Blazor Server front end, .NET 7 console tool, and WPF desktop client.
- Refreshed multilingual documentation and portfolio material for the new capabilities.

## 2022-06-02
- Bootstrapped the BillingSuite .NET MAUI 6 solution targeting Android, iOS, MacCatalyst and Windows.
- Delivered end-to-end CRUD flows for clients, products, invoices and invoice lines backed by a local SQLite database and demo seed data.
- Applied 2022 MAUI patterns: Shell navigation, CommunityToolkit.Mvvm, dependency injection and modular repositories/services.
