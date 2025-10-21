# BillingSuite .NET 9 (MAUI 9.0.120 SR12 & Full Stack)

Suite de facturation .NET 9 alignee sur les nouveautes disponibles au 21/10/2025. La solution illustre une experience coherente entre MAUI, WPF, Blazor Server, Minimal API, Worker et console autour d un noyau fonctionnel partage.

## Contenu de la solution
```
BillingSuite.sln
|- BillingSuite.Domain/          # Modeles, seed data (collection expressions C# 12) et depots exposes aux autres projets
|- BillingSuite.Maui/            # Application MAUI 9.0.120 SR12 multi-plateforme (Android, iOS, MacCatalyst, Windows) avec SQLite et CommunityToolkit
|- BillingSuite.Desktop/         # Client WPF .NET 9 pour postes Windows
|- BillingSuite.Web/             # Blazor Server .NET 9 avec formulaires CRUD
|- BillingSuite.Api/             # Minimal API .NET 9 (TypedResults, OutputCache, RateLimiter, Swagger, HealthCheck)
|- BillingSuite.Console/         # Interface CLI pour operations de facturation offline
|- BillingSuite.Worker/          # Service en arriere-plan .NET 9 (BackgroundService + TimeProvider) pour rappels de factures
```

## Nouveautes 2025-10-21
- Passage a .NET MAUI 9.0.120 SR12 et synchronisation des workloads .NET 9 pour toutes les applications clientes.
- Introduction du modele `BillingSummary` et de l endpoint `/api/dashboard` avec invalidation OutputCache afin de partager un tableau de bord temps reel entre API, Blazor, console, WPF et worker.
- Tableaux de bord enrichis : MAUI expose total facture, panier moyen et statuts; Blazor affiche les memes metriques; la console propose une vue dediee et le client WPF integre une barre d etat dynamique.
- Le worker `InvoiceReminder` journalise l etat global avant chaque campagne de rappel pour faciliter la supervision.
- Documentation multilingue et fiche portfolio mises a jour pour refleter les nouveaux cas d utilisation et le scenario de facturation complet.

## Nouveautes 2024-12-19
- Migration complete de toute la solution vers .NET 9 et MAUI 9.0 (Android, iOS, MacCatalyst, Windows) avec alignement des toolkits.
- Harmonisation des applications web, API, desktop, console et worker autour du noyau commun `BillingSuite.Domain` net9.
- Mise a niveau des charges de travail MAUI et des documentations de demarrage (framework net9.0-*) pour simplifier les scenarios multi plateformes.
- Actualisation du jeu de tests manuels CRUD (clients, produits, factures, details) sur chaque front-end pour garantir la parite fonctionnelle.
- Synchronisation des documents multilingues et de la fiche portfolio afin de mettre en avant la release .NET 9.

## Fonctionnalites clefs
- CRUD complet pour clients, produits, factures et details avec seed data coherent.
- Noyau `BillingSuite.Domain` partage entre toutes les applications (modeles, interfaces, depots, helpers SQLite).
- Tableau de bord unifie via `BillingSummary` : endpoint `/api/dashboard`, vue console dediee, barre d etat WPF et journalisation worker.
- Experiences dediees : MAUI mobile/desktop, Blazor Server, WPF, console, API REST et Worker pour automatisations.
- Swagger/OpenAPI, invalidation des caches OutputCache, RateLimiter et surveillance `/health`.
- Utilisation de concepts .NET 9 / C# 12 : primary constructors, collection expressions, `TimeProvider`, `Host.CreateApplicationBuilder`.

## Technologies
- .NET 9 et .NET MAUI 9.0 (Single Project).
- CommunityToolkit.Maui 9.0.0, CommunityToolkit.Mvvm 8.2.0.
- sqlite-net-pcl 1.8.x pour la persistence embarquee.
- ASP.NET Core Minimal API (.NET 9) avec SwaggerGen, TypedResults, OutputCache, RateLimiter et HealthChecks.
- Blazor Server .NET 9.
- WPF .NET 9 pour un poste Windows natif.
- Worker service .NET 9 (Microsoft.Extensions.Hosting, BackgroundService).

## Prerequis
1. SDK .NET 9.0.100 (ou superieur) avec workloads MAUI 9 installes :
   ```powershell
   dotnet workload install maui --skip-manifest-update
   dotnet workload restore
   ```
   *(utiliser `--skip-manifest-update` si l environnement bloque la signature des manifestes)*
2. Visual Studio 2022 17.11+ (charges MAUI/Blazor/WPF) ou CLI .NET 9.
3. Windows 11/10 pour WPF et la cible WinUI MAUI (macOS requis pour builds iOS/MacCatalyst).

## Demarrage rapide
### MAUI (desktop Windows)
```powershell
cd BillingSuite.Maui
dotnet build -t:Run -f net9.0-windows10.0.19041.0
```

### API REST
```powershell
cd BillingSuite.Api
dotnet run
# Swagger: https://localhost:5001/swagger
# Health:  https://localhost:5001/health
```

### Worker (rappels de factures)
```powershell
cd BillingSuite.Worker
dotnet run
```

### Blazor Server
```powershell
cd BillingSuite.Web
dotnet run
```

### Console
```powershell
cd BillingSuite.Console
dotnet run
```

### Desktop WPF
```powershell
cd BillingSuite.Desktop
dotnet run
```

## Extension et integration
- Substituer `InMemoryBillingRepository` par un stockage EF Core, Dapper ou microservices specialises.
- Ajouter authentification (Identity, Azure AD) sur l API et Blazor pour securiser les flux.
- Brancher les clients console/WPF sur l API via HttpClient pour un mode connecte hybride.
- Orchestrer le Worker via un orchestrateur (Azure WebJobs, containers) et pousser les notifications vers un bus (Service Bus, RabbitMQ).
- Industrialiser la livraison (GitHub Actions, Azure DevOps) pour cibler mobile et desktop.

## Licence
Depot destine a la demonstration technique. Adaptations commerciales autorisees apres validation.
