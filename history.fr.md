# Historique (français)

## 2023-10-11
- Migration vers .NET MAUI 7.0.96 et mise a jour des toolkits (CommunityToolkit.Maui 5.2.0, CommunityToolkit.Mvvm 8.2.0).
- API Minimal enrichie avec TypedResults, validation, OutputCache, RateLimiter et CRUD dedie des details `/invoices/{invoiceId}/details`.
- Depot memoire renforce pour gerer le CRUD des lignes, conserver les horodatages et recalculer automatiquement les totaux.
- Editeur Blazor renforce (validation client + message d erreur) et documentation multilingue/portfolio synchronises.

## 2022-11-08
- Migration de BillingSuite vers .NET 7 / MAUI 7.0.49 avec CommunityToolkit.Maui 2.0.0 et CommunityToolkit.Mvvm 8.0.0.
- Extraction du noyau fonctionnel dans `BillingSuite.Domain` (modeles, seed data, depot memoire partage).
- Ajout des nouvelles applications : API REST Minimal API, Blazor Server, console .NET 7 et desktop WPF.
- Mise a jour de la documentation multilingue et preparation du support portfolio.

## 2022-06-02
- Initialisation de BillingSuite .NET MAUI 6 avec support Android, iOS, MacCatalyst et Windows.
- Livraison de tous les flux CRUD (clients, produits, factures, details) avec persistence SQLite locale et donnees de demonstration.
- Adoption des patrons MAUI 2022 : Shell, CommunityToolkit.Mvvm, injection de dependances et services partages.
