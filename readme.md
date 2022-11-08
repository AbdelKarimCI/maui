# BillingSuite .NET 7 (MAUI & Full Stack)

Suite de facturation construite autour de .NET 7 et des technologies disponibles. La solution illustre une experience coherent entre mobile/desktop (.NET MAUI), web (Blazor Server), API REST (Minimal API) et outils back office (console et WPF), le tout appuye sur un noyau fonctionnel partage.

## Contenu de la solution
```
BillingSuite.sln
├─ BillingSuite.Domain/          # Modeles, interfaces et seed data partages (sqlite-net, repository memoire)
├─ BillingSuite.Maui/            # Application MAUI multiplateforme (Android, iOS, MacCatalyst, Windows)
├─ BillingSuite.Desktop/         # Application WPF .NET 7 dediee aux postes Windows
├─ BillingSuite.Web/             # Application web Blazor Server avec formulaires CRUD
├─ BillingSuite.Api/             # API REST Minimal API + Swagger pour toutes les entites
└─ BillingSuite.Console/         # Interface CLI pour les operations rapides et la facturation offline
```

## Fonctionnalites clefs
- CRUD complet sur clients, produits, factures et lignes de facture.
- Seed data coherente via `BillingSuite.Domain.SampleData` et depot en memoire partage.
- Migration MAUI vers .NET 7.0.49 : Shell, CommunityToolkit.Maui 2.0.0, CommunityToolkit.Mvvm 8.0.0, SQLite locale.
- API REST documentee (Swagger) pour integrer mobiles, web ou ERP.
- Blazor Server pour une experience web productivite (tableaux, formulaires, generation de numero de facture).
- Console et WPF : outils complementaires pour les equipes operations/finance.

## Technologies
- .NET 7 GA et .NET MAUI 7.0.49.
- CommunityToolkit.Maui 2.0.0 et CommunityToolkit.Mvvm 8.0.0.
- sqlite-net-pcl 1.8.x pour la persistance locale.
- ASP.NET Core Minimal API + SwaggerGen.
- Blazor Server et Razor Components.
- WPF .NET 7 pour un poste Windows natif.

## Prerequis
1. SDK .NET 7.0.10x (ou superieur) avec workloads MAUI 7 installes :
   ```powershell
   dotnet workload install maui
   ```
2. Visual Studio 2022 17.4+ (MAUI/Blazor/WPF) ou CLI .NET 7.
3. Windows 11/10 pour WPF et le head WinUI MAUI. macOS requis pour les builds iOS/MacCatalyst.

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
- Remplacer `InMemoryBillingRepository` par une implementation EF Core ou microservices.
- Partager le noyau `BillingSuite.Domain` avec des tests unitaires xUnit ou SpecFlow.
- Ajouter l authentification (Identity, Azure AD) dans l API et Blazor pour une experience securisee.
- Connecter la console ou WPF a l API via HttpClient pour basculer en mode connecte.

## Licence
Depot destine a la demonstration technique. Adaptations commerciales autorisees apres validation.



