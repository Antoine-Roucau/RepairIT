# RepairIT

Application de gestion pour RepairIT, société de réparation et de vente d'ordinateurs.
L'application est découpée en micro-services ASP.NET Core avec un front Blazor.

## Version 1

- Création de la solution et des projets (front et APIs)
- CRUD des ordinateurs (`RepairIT.CatalogService`)
- Création des utilisateurs (`RepairIT.UserService`)
- EF Core et initialisation de la base
- Tests unitaires (`tests/RepairIT.Tests`)
- Injection des dépendances, Logging et Configuration

## Version 2

- Gestion des clients : ajouter, modifier, exporter (`RepairIT.CustomerService`)
- Gestion des réparations : enregistrer, clôturer, archiver (`RepairIT.RepairService`)
- Passage de SQLite à PostgreSQL (port 5432)
- Tests unitaires des clients et des réparations

## Lancement

- Prérequis : Docker (pour PostgreSQL) et le SDK .NET 10
- Tous les projets : `start-all.bat` (démarre PostgreSQL avec Docker, puis tous les services)
- Tests : `dotnet test`

## Architecture

| Projet                           | Rôle                                   |
|----------------------------------|----------------------------------------|
| RepairIT.Client                  | Front Blazor (port 5000)               |
| RepairIT.Gateway                 | Point d'entrée unique vers les APIs    |
| RepairIT.AuthentificationService | Authentification (Keycloak)            |
| RepairIT.UserService             | Utilisateurs                           |
| RepairIT.CatalogService          | Ordinateurs                            |
| RepairIT.CustomerService         | Clients                                |
| RepairIT.RepairService           | Réparations                            |
| RepairIT.SalesService            | Ventes (V3)                            |
| RepairIT.Shared                  | Classes partagées (requêtes, DTO, enums) |
| RepairIT.Tests                   | Tests unitaires                        |

Chaque service est organisé en dossiers : `Entite` (tables), `DB` (contexte, initialisation, migrations),
`Services` (logique métier) et `Controllers` (routes HTTP).

## Endpoints de la V2

| Méthode | Route                              | Rôle                                   |
|---------|------------------------------------|----------------------------------------|
| GET     | `/api/clients`                     | liste des clients                      |
| POST    | `/api/clients`                     | ajouter un client                      |
| PUT     | `/api/clients/{id}`                | modifier un client                     |
| GET     | `/api/clients/export`              | exporter les clients (fichier CSV)     |
| GET     | `/api/reparations`                 | réparations en cours (`?archivees=true` pour les archives) |
| POST    | `/api/reparations`                 | enregistrer une réparation             |
| PUT     | `/api/reparations/{id}/cloturer`   | clôturer une réparation (avec montant) |
| PUT     | `/api/reparations/{id}/archiver`   | archiver une réparation clôturée       |
| GET     | `/api/types-reparation`            | liste des types de réparation          |

## Modèles de base de données

Un serveur PostgreSQL avec une base par micro-service : `catalog_db`, `user_db`, `customer_db`,
`repair_db` et `sales_db` (créées par `docker/postgres/init.sql`).

### catalog_db – Ordinateurs

| Colonne       | Type          | Contrainte                     |
|---------------|---------------|--------------------------------|
| Id            | int           | clé primaire                   |
| Marque        | texte (100)   | obligatoire                    |
| Modele        | texte (100)   | obligatoire                    |
| Processeur    | texte (100)   | obligatoire                    |
| RamGo         | int           |                                |
| StockageGo    | int           |                                |
| Type          | texte         | Portable, Fixe ou ToutEnUn     |
| Prix          | decimal(10,2) |                                |
| QuantiteStock | int           |                                |
| DateAjout     | date          | remplie à la création          |

### user_db – Utilisateurs

| Colonne        | Type        | Contrainte                          |
|----------------|-------------|-------------------------------------|
| Id             | int         | clé primaire                        |
| KeycloakUserId | texte (64)  | `non-synchronise` par défaut        |
| Nom            | texte (100) | obligatoire                         |
| Prenom         | texte (100) | obligatoire                         |
| Email          | texte (200) | obligatoire, unique                 |
| Role           | texte       | Gestionnaire ou Administrateur      |
| EstActif       | bool        | vrai à la création                  |

Pas de mot de passe en base : l'authentification sera gérée par Keycloak.

### customer_db – Clients

| Colonne        | Type        | Contrainte                          |
|----------------|-------------|-------------------------------------|
| Id             | int         | clé primaire                        |
| Nom            | texte (100) | obligatoire                         |
| Prenom         | texte (100) | obligatoire                         |
| Telephone      | texte (20)  | obligatoire                         |
| Email          | texte (200) | facultatif                          |
| AdressePostale | texte (300) | obligatoire                         |
| DateCreation   | date        | remplie à la création               |

### repair_db – TypesReparation

| Colonne | Type        | Contrainte           |
|---------|-------------|----------------------|
| Id      | int         | clé primaire         |
| Libelle | texte (100) | obligatoire, unique  |

Remplie au démarrage avec les 9 types du sujet (Diagnostic, Réinstallation Windows, Nettoyage complet,
Changement écran, Changement SSD, Changement RAM, Changement batterie, Suppression virus,
Récupération de données).

### repair_db – Reparations

| Colonne          | Type          | Contrainte                                          |
|------------------|---------------|-----------------------------------------------------|
| Id               | int           | clé primaire                                        |
| DateDepot        | date          | remplie à l'enregistrement                          |
| DateCloture      | date          | vide tant que la réparation n'est pas clôturée      |
| Statut           | texte         | EnAttente, Diagnostic, EnCours, Termine, Livre, Annule |
| Montant          | decimal(10,2) | renseigné à la clôture                              |
| ClientId         | int           | id du client (customer_db)                          |
| OrdinateurId     | int           | id de l'ordinateur (catalog_db)                     |
| UtilisateurId    | int           | id de l'utilisateur qui enregistre (user_db)        |
| TypeReparationId | int           | clé étrangère vers TypesReparation                  |
| Description      | texte (500)   | facultatif                                          |
| EstArchivee      | bool          | faux à l'enregistrement                             |

## Choix techniques

- **Une base par micro-service** : chaque service reste indépendant des autres.
- **PostgreSQL dans Docker** : un seul conteneur sur le port 5432, plus simple à lancer qu'une
  installation locale. Les chaînes de connexion sont dans `appsettings.json` et sont remplacées par
  des variables d'environnement dans `docker-compose.yml`.
- **Initialisation de la base** : au démarrage, chaque service applique les migrations EF Core puis
  ajoute des données de départ si la table est vide.
- **Enums enregistrés en texte** (en base et dans le JSON) : plus lisible qu'un nombre.
- **DTO et requêtes dans `RepairIT.Shared`** : l'API ne renvoie pas directement les entités, et les
  requêtes contiennent la validation des champs (`[Required]`, `[StringLength]`…).
- **Keycloak non géré pour l'instant** : un nouvel utilisateur reçoit la valeur par défaut
  `non-synchronise` pour `KeycloakUserId`.
- **Email unique** : un index unique en base, et le service renvoie une erreur 409 si l'email existe déjà.
- **Export des clients en CSV** avec `;` comme séparateur, pour qu'Excel en français l'ouvre
  directement en colonnes.
- **Types de réparation dans une table** et non dans un enum : l'administrateur pourra les gérer
  (ajout, modification) sans changer le code.
- **ClientId, OrdinateurId et UtilisateurId sans clé étrangère** : ces données sont dans d'autres bases,
  une clé étrangère entre deux bases n'est pas possible.
- **Clôturer** passe la réparation au statut `Termine`, avec la date de clôture et le montant.
  **Archiver** n'est possible que pour une réparation clôturée : elle disparaît de la liste des
  réparations en cours sans être supprimée. Dans les autres cas, le service renvoie une erreur 409.
- **Injection des dépendances** : le contexte EF Core et les services sont enregistrés dans `Program.cs`
  (`AddDbContext`, `AddScoped`). Les contrôleurs reçoivent une interface, ce qui permet de la
  remplacer par un faux service dans les tests.
- **Logging** : `ILogger` est injecté dans les services. `LogInformation` pour les actions réussies,
  `LogWarning` pour les échecs (élément introuvable, opération impossible).
- **Configuration** : `IConfiguration` lit dans `appsettings.json` les chaînes de connexion et la valeur
  Keycloak par défaut.
- **Tests** : xUnit et Moq, avec une base EF Core en mémoire différente pour chaque test.
  Sont testés les services des ordinateurs, des utilisateurs, des clients et des réparations,
  ainsi que le contrôleur des utilisateurs.