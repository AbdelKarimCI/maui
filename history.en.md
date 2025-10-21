# History (English)

## 2025-10-21
- Upgraded every workload to .NET MAUI 9.0.120 SR12 while keeping all front ends aligned on .NET 9.
- Introduced the BillingSummary aggregate plus the /api/dashboard endpoint with OutputCache invalidation.
- Enriched dashboards: MAUI surfaces totals, averages and statuses; the console gains a dedicated view; Blazor shows the same metrics; the WPF client adds a live status bar.
- The InvoiceReminder worker now logs the global state before sending reminders to ease supervision.
- Updated multilingual documentation and the portfolio entry to highlight the new usage scenarios.

## 2024-12-19
- Upgraded the full suite to .NET 9 and MAUI 9.0, aligning CommunityToolkit.Maui with 9.0.0 for 2024 workloads.
- Kept every application (web, API, desktop, console, worker) on the shared `BillingSuite.Domain` core targeting net9.
- Synced the multilingual documentation and portfolio entry, validating CRUD journeys ahead of the .NET 9 showcase.

## 2023-11-23
- Upgraded the full stack to .NET 8 and MAUI 8.0.3, aligning CommunityToolkit.Maui with 6.0.0 and enabling C# 12 scenarios.
- Introduced the `BillingSuite.Worker` background service (BackgroundService, TimeProvider, PeriodicTimer) to surface invoice reminders.
- Exposed a `/health` endpoint in the Minimal API to simplify production monitoring.
- Modernized sample data (C# 12 collection expressions, ASCII normalization) and polished the shared domain.
- Synced multilingual documentation and the portfolio to advertise the .NET 8 release.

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
