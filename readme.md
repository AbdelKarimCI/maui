# BillingSuite .NET 7 (MAUI 7.0.96 & Full Stack)

Suite de facturation .NET 7 alignee sur les nouveautes disponibles au 11/10/2023. La solution illustre une experience coherente entre MAUI, WPF, Blazor Server, Minimal API et console autour d un noyau fonctionnel partage.

## Contenu de la solution
```
BillingSuite.sln
|- BillingSuite.Domain/          # Modeles, seed data et depots memoire exposes aux autres projets
|- BillingSuite.Maui/            # Application MAUI multi-plateforme (Android, iOS, MacCatalyst, Windows)
|- BillingSuite.Desktop/         # Client WPF .NET 7 pour postes Windows
|- BillingSuite.Web/             # Blazor Server .NET 7 avec formulaires CRUD
|- BillingSuite.Api/             # Minimal API .NET 7 (TypedResults, OutputCache, RateLimiter, Swagger)
|- BillingSuite.Console/         # Interface CLI pour operations de facturation offline
```

## Nouveautes 2023-10-11
- Migration vers .NET MAUI 7.0.96 avec CommunityToolkit.Maui 5.2.0 et CommunityToolkit.Mvvm 8.2.0.
- Enrichissement de l API Minimal : TypedResults, validation, OutputCache, RateLimiter et CRUD dedie des lignes `/invoices/{invoiceId}/details`.
- Renforcement du depot en memoire (`InMemoryBillingRepository`) avec verrous precis, sauvegarde detaillee des lignes, recalcul automatique des totaux et validation metier.
- Amelioration de l editeur de factures Blazor Server via des gardes sur le choix du client et des lignes avant enregistrement.
- Documentation multilingue et dossier portfolio ajustes pour refleter cet increment.

## Fonctionnalites clefs
- CRUD complet pour clients, produits, factures et details avec seed data coherent.
- Noyau `BillingSuite.Domain` partage entre toutes les applications (modeles, interfaces, depots, helpers SQLite).
- Experiences adapteees a chaque canal : MAUI mobile/desktop, Blazor Server, WPF, console et API REST.
- Swagger/OpenAPI et invalidation automatique des caches OutputCache apres chaque mutation.
- Scripts de demarrage simples pour tester rapidement chaque composant.

## Technologies
- .NET 7 et .NET MAUI 7.0.96 (Single Project).
- CommunityToolkit.Maui 5.2.0, CommunityToolkit.Mvvm 8.2.0.
- sqlite-net-pcl 1.8.x pour la persistence embarquee.
- ASP.NET Core Minimal API (.NET 7) avec SwaggerGen, TypedResults, OutputCache et RateLimiter.
- Blazor Server .NET 7.
- WPF .NET 7 pour un poste Windows natif.

## Prerequis
1. SDK .NET 7.0.10x (ou superieur) avec workloads MAUI 7 installes :
   ```powershell
   dotnet workload install maui
   ```
2. Visual Studio 2022 17.4+ (charges MAUI/Blazor/WPF) ou CLI .NET 7.
3. Windows 11/10 pour WPF et la cible WinUI MAUI (macOS requis pour builds iOS/MacCatalyst).

## Demarrage rapide
### MAUI (desktop Windows)
```powershell
cd BillingSuite.Maui
dotnet build -t:Run -f net7.0-windows10.0.19041.0
```

### API REST
```powershell
cd BillingSuite.Api
dotnet run
# Swagger: https://localhost:5001/swagger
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
- Remplacer `InMemoryBillingRepository` par un stockage EF Core, Dapper ou microservices specialises.
- Ajouter authentification (Identity, Azure AD) sur l API et Blazor pour securiser les flux.
- Connecter les clients console/WPF a l API via HttpClient pour un mode connecte hybride.
- Industrialiser la livraison (GitHub Actions, Azure DevOps) pour cibler mobile et desktop.

## Licence
Depot destine a la demonstration technique. Adaptations commerciales autorisees apres validation.
