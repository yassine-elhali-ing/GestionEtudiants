# Gestion des étudiants

Application web pour gérer les fiches d’étudiants, réalisée avec ASP.NET Core MVC, Entity Framework Core et SQL Server.

## Pourquoi ce projet ?

Des listes tenues à la main ou dans des fichiers dispersés sont difficiles à chercher et à maintenir à jour. Cette application les réunit dans une seule base de données.

## Fonctionnalités

- Liste triée par nom et prénom.
- Recherche par nom, prénom ou email.
- Ajout, modification et suppression avec confirmation.
- Validation des formulaires et protection contre les requêtes intersites (CSRF).

## Aperçu

### Accueil
![Accueil](docs/screenshots/accueil.png)

### Liste des étudiants
![Liste des étudiants](docs/screenshots/liste.png)

### Recherche
![Recherche](docs/screenshots/recherche.png)

### Ajout
![Ajout](docs/screenshots/ajout.png)

### Modification
![Modification](docs/screenshots/modification.png)

### Suppression
![Suppression](docs/screenshots/suppression.png)

_Captures réalisées avec des données fictives._

## Technologies

C#, .NET 10, ASP.NET Core MVC, Entity Framework Core 10, SQL Server, Razor, Bootstrap.

## Structure

```text
GestionEtudiants/
  Controllers/  actions HTTP
  Models/       modèle Etudiant et validation
  Data/         contexte Entity Framework
  Migrations/   schéma de la base
  Views/        pages Razor
  wwwroot/      CSS, JavaScript et bibliothèques
```

## Données

| Champ | Règle |
| --- | --- |
| Id | généré automatiquement |
| Nom, Prenom | obligatoires |
| Age | entre 15 et 100 |
| Email | facultatif, format vérifié |

## Installation

Prérequis : SDK .NET 10 et SQL Server (LocalDB, installé avec Visual Studio, suffit).

```bash
cd GestionEtudiants
dotnet tool install --global dotnet-ef
dotnet ef database update
dotnet run
```

Ouvrez l’adresse affichée dans le terminal. Pour un autre serveur SQL, modifiez la chaîne `DefaultConnection` dans `appsettings.json`.

## Limites et évolutions

- Pas d’authentification : toute personne ayant accès au site peut modifier les données.
- Pas de pagination ni de tests automatisés.
