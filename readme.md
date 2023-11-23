# BillingSuite .NET 8 (MAUI 8.0.3 & Full Stack)

Suite de facturation .NET 8 alignee sur les nouveautes disponibles au 23/11/2023. La solution illustre une experience coherente entre MAUI, WPF, Blazor Server, Minimal API, Worker et console autour d un noyau fonctionnel partage.

## Contenu de la solution
```
BillingSuite.sln
|- BillingSuite.Domain/          # Modeles, seed data (collection expressions C# 12) et depots exposes aux autres projets
|- BillingSuite.Maui/            # Application MAUI 8.0.3 multi-plateforme (Android, iOS, MacCatalyst, Windows) avec SQLite et CommunityToolkit
|- BillingSuite.Desktop/         # Client WPF .NET 8 pour postes Windows
|- BillingSuite.Web/             # Blazor Server .NET 8 avec formulaires CRUD
|- BillingSuite.Api/             # Minimal API .NET 8 (TypedResults, OutputCache, RateLimiter, Swagger, HealthCheck)
|- BillingSuite.Console/         # Interface CLI pour operations de facturation offline
|- BillingSuite.Worker/          # Service en arriere-plan .NET 8 (BackgroundService + TimeProvider) pour rappels de factures
```

## Nouveautes 2023-11-23
- Migration complete vers .NET 8 / MAUI 8.0.3 avec CommunityToolkit.Maui 6.0.0 et compatibilite C# 12.
- Ajout d un Worker service (`BillingSuite.Worker`) illustre via `BackgroundService`, `TimeProvider` et `PeriodicTimer` pour la detection proactive des factures a echeance.
- Minimal API enrichie d un endpoint de supervision (`/health`) via HealthChecks pour faciliter le monitoring.
- Jeu de donnees de demonstration modernise (collection expressions, normalisation ASCII) et refactorisation pour net8.
- Mises a jour de la documentation multilingue et du portfolio afin de refleter cette release.

## Fonctionnalites clefs
- CRUD complet pour clients, produits, factures et details avec seed data coherent.
- Noyau `BillingSuite.Domain` partage entre toutes les applications (modeles, interfaces, depots, helpers SQLite).
- Experiences dediees : MAUI mobile/desktop, Blazor Server, WPF, console, API REST et Worker pour automatisations.
- Swagger/OpenAPI, invalidation des caches OutputCache, RateLimiter et surveillance `/health`.
- Utilisation de concepts .NET 8 / C# 12 : primary constructors, collection expressions, `TimeProvider`, `Host.CreateApplicationBuilder`.

## Technologies
- .NET 8 et .NET MAUI 8.0.3 (Single Project).
- CommunityToolkit.Maui 6.0.0, CommunityToolkit.Mvvm 8.2.0.
- sqlite-net-pcl 1.8.x pour la persistence embarquee.
- ASP.NET Core Minimal API (.NET 8) avec SwaggerGen, TypedResults, OutputCache, RateLimiter et HealthChecks.
- Blazor Server .NET 8.
- WPF .NET 8 pour un poste Windows natif.
- Worker service .NET 8 (Microsoft.Extensions.Hosting, BackgroundService).

## Prerequis
1. SDK .NET 8.0.100 (ou superieur) avec workloads MAUI 8 installes :
   ```powershell
   dotnet workload install maui --skip-manifest-update
   dotnet workload restore
   ```
   *(utiliser `--skip-manifest-update` si l environnement bloque la signature des manifestes)*
2. Visual Studio 2022 17.8+ (charges MAUI/Blazor/WPF) ou CLI .NET 8.
3. Windows 11/10 pour WPF et la cible WinUI MAUI (macOS requis pour builds iOS/MacCatalyst).

## Demarrage rapide
### MAUI (desktop Windows)
```powershell
cd BillingSuite.Maui
dotnet build -t:Run -f net8.0-windows10.0.19041.0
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


