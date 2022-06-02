# BillingSuite MAUI 6.0

Application de facturation multiplateforme bâtie avec .NET MAUI 6. Elle propose un ensemble complet de fonctionnalités CRUD pour la gestion des clients, des produits, des factures et des lignes de détail, tout en illustrant les nouveautés clés de la plateforme MAUI.

## Fonctionnalités principales
- Tableau de bord synthétique avec les indicateurs clés (clients, produits, factures, chiffre du mois et balance en attente).
- Gestion complète des clients et des produits (création, consultation, modification, suppression) avec navigation Shell et interactions gestuelles.
- Gestion des factures incluant la composition de lignes à partir du catalogue produit, le calcul des montants et la génération automatique de numéros.
- Persistance locale via SQLite (`sqlite-net-pcl`) avec préremplissage d’exemples pour la démonstration.
- Architecture MVVM basée sur `CommunityToolkit.Mvvm` et services partagés, injection de dépendances MAUI et helpers partagés.

## Structure du projet
```
BillingSuite.sln
└─ BillingSuite.Maui/
   ├─ App.xaml / AppShell.xaml            # Composition de l’interface et navigation Shell
   ├─ MauiProgram.cs                      # Configuration MAUI, DI, CommunityToolkit
   ├─ Models/                             # Entités Client, Product, Invoice, InvoiceDetail
   ├─ Services/                           # Accès SQLite, données de démonstration
   ├─ Repositories/                       # Couche d’accès aux données (async)
   ├─ ViewModels/                         # Logique de présentation (Dashboard, CRUD)
   ├─ Pages/                              # Pages XAML pour tableau de bord et écrans CRUD
   └─ Platforms/                          # Fichiers spécifiques Android, iOS, MacCatalyst, Windows
```

## Technologies et librairies
- .NET 6.0 + MAUI (GA mai 2022)
- `CommunityToolkit.Maui` 1.0.x pour les contrôles et helpers ajoutés
- `CommunityToolkit.Mvvm` 7.1.x pour l’implémentation MVVM moderne
- `sqlite-net-pcl` 1.8.x pour l’accès aux données locales asynchrones

## Pré-requis
1. SDK .NET 6.0.3xx (ou supérieur compatible) et workloads MAUI installés :
   ```powershell
   dotnet workload install maui
   ```
2. Visual Studio 2022 17.3 Preview (ou VS Code + CLI) avec les outils MAUI.
3. Émulateur Android, iOS ou machine Windows pour exécuter et tester l’application.

## Démarrage rapide
```powershell
# Restaurer et construire
cd BillingSuite.Maui
dotnet restore

# Exécuter sous Windows (WinUI)
dotnet build -t:Run -f net6.0-windows10.0.19041.0

# Exécuter sur Android
dotnet build -t:Run -f net6.0-android
```
Les workloads iOS/MacCatalyst nécessitent macOS avec Xcode 13.4.

## Points d’extension
- Intégration aisée d’API REST en remplaçant la couche `Repositories` par des adaptateurs.
- Ajout d’authentification ou de synchronisation distante via `CommunityToolkit.Maui`.
- Génération de documents PDF (factures) ou export (CSV/Excel) à partir des données en mémoire.

## Licence
Ce dépôt est fourni à des fins de démonstration technique et peut servir de base à un projet commercial après adaptation.
