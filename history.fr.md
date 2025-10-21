# Historique (français)

## 2025-10-21
- Mise a niveau vers .NET MAUI 9.0.120 SR12 et alignement des workloads .NET 9 sur l ensemble des projets clients.
- Creation du resume BillingSummary et de l endpoint /api/dashboard pour alimenter les tableaux de bord avec invalidation OutputCache.
- Tableaux de bord enrichis : application MAUI (totaux, panier moyen, statuts), console (vue dediee), Blazor (metriques detaillees) et client WPF (barre d etat dynamique).
- Worker InvoiceReminder journalisant la synthese globale a chaque cycle pour faciliter la supervision.
- Documentation multilingue et fiche portfolio mises a jour pour decrire les nouveaux cas d'utilisation.

## 2024-12-19
- Migration complete de la solution vers .NET 9 et MAUI 9.0 avec alignement sur CommunityToolkit.Maui 9.0.0.
- Harmonisation des applications web, API, desktop, console et worker autour du noyau `BillingSuite.Domain` cible net9.
- Documentation (readme, historiques multilingues, portfolio) synchronisee sur la release .NET 9 avec verification des parcours CRUD principaux.

## 2023-11-23
- Migration complete vers .NET 8 et MAUI 8.0.3 avec mise a jour de CommunityToolkit.Maui 6.0.0.
- Creation du service `BillingSuite.Worker` (BackgroundService, TimeProvider, PeriodicTimer) pour automatiser les rappels de factures.
- Ajout d un endpoint `/health` dans l API Minimal afin de faciliter la supervision.
- Modernisation des donnees de demonstration (collection expressions C# 12, normalisation ASCII) et nettoyage du domaine.
- Documentation multilingue et portfolio synchronises avec la release .NET 8.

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
