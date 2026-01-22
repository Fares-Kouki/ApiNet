# ChatNet — Library Web API (.NET 8, Clean Architecture)
API REST “bibliothèque” prête à l’emploi en **.NET 8**, conçue comme un **starter Clean Architecture** : claire à lire, facile à tester, et simple à faire évoluer.

Pour un projet .NET moderne avec de vraies bases (API + Auth + DB + CQRS + tests), partir de celui‑ci et itérer.

## Points forts
- REST API (Controllers) + Swagger (OpenAPI)
- Architecture Clean Architecture : Domain / Application / Infrastructure / WebApi
- EF Core + SQLite
- CQRS avec MediatR
- Validation avec FluentValidation (pipeline)
- Auth JWT + ASP.NET Core Identity
- Autorisation par rôles : `Admin`, `Librarian`, `Member`
- Seed au démarrage (rôles + comptes + données de démo)
- Gestion d’erreurs centralisée (middleware) avec codes HTTP cohérents
- Tests unitaires (handlers CQRS) + tests d’intégration (WebApplicationFactory + SQLite in-memory)

## Stack
- .NET 8 (repo “pinné” via `global.json`)
- ASP.NET Core Web API
- EF Core (SQLite)
- MediatR
- FluentValidation
- ASP.NET Core Identity
- xUnit + FluentAssertions

## Structure (Clean Architecture)
- `src/Library.Domain`
  - Entités et règles métier (`Author`, `Book`, `BookCopy`, `Loan`, `Reservation`)
- `src/Library.Application`
  - CQRS (commands/queries/handlers)
  - Validations
  - Exceptions + contrats (abstractions)
- `src/Library.Infrastructure`
  - EF Core `LibraryDbContext` (Identity inclus)
  - DI + seed (`DbInitializer`)
- `src/Library.WebApi`
  - API (controllers)
  - JWT + policies
  - Swagger
  - Middleware d’erreurs
- `tests/`
  - `tests/Library.Application.UnitTests`
  - `tests/Library.WebApi.IntegrationTests`

## Démarrage rapide
Prérequis : SDK **.NET 8**.

Depuis la racine :

```bash
dotnet restore Library.sln
dotnet run --project src/Library.WebApi
```

Swagger :
- https://localhost:7071/swagger
- http://localhost:5071/swagger

Si macOS te demande le certificat HTTPS de dev :

```bash
dotnet dev-certs https --trust
```

## Auth (JWT) — tester en 2 minutes
### Comptes de démo (seed)
Mot de passe : `Password1!`
- `admin@local` (role `Admin`)
- `librarian@local` (role `Librarian`)
- `member@local` (role `Member`)

### Récupérer un token
Via Swagger : `POST /api/auth/login`.

Ou en cURL :

```bash
curl -s http://localhost:5071/api/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"email":"admin@local","password":"Password1!"}'
```

Puis dans Swagger : bouton **Authorize** → `Bearer <token>`.

## Base de données
La connexion par défaut est définie dans `src/Library.WebApi/appsettings.json` :
- `ConnectionStrings:LibraryDb = Data Source=library.db`

Note : selon ton dossier de lancement, le fichier `library.db` peut être créé dans le répertoire courant (souvent `src/Library.WebApi`).

Au démarrage, l’application applique les migrations si elles existent, sinon elle fait un `EnsureCreated()` (voir `DbInitializer`).

## Configuration JWT
Dans `src/Library.WebApi/appsettings.json` :
- `Jwt:SigningKey` (min 32 caractères)
- `Jwt:Issuer`
- `Jwt:Audience`
- `Jwt:ExpireMinutes`

En production : ne garde pas la clé de dev — utilise un secret long/robuste via variables d’environnement ou un secret manager.

## Endpoints principaux
Auth
- `POST /api/auth/login` : récupère un JWT
- `POST /api/auth/register` : **Admin only** (crée un user + rôle)

Catalogue
- `GET /api/authors` (public)
- `POST /api/authors` (**Admin/Librarian**)
- `GET /api/authors/{id}` (public)

- `GET /api/books` (public)
- `POST /api/books` (**Admin/Librarian**)
- `GET /api/books/{id}` (public)

Inventaire
- `GET /api/inventory/books/{bookId}/copies` (public)
- `POST /api/inventory/copies` (**Admin/Librarian**)

Emprunts
- `GET /api/loans` (**Admin/Librarian**)
- `POST /api/loans` (**Admin/Librarian**) : emprunter une copie
- `POST /api/loans/{loanId}/return` (**Admin/Librarian**) : retour

Réservations
- `GET /api/reservations` (auth)
- `POST /api/reservations` (auth)
- `DELETE /api/reservations/{reservationId}` (auth)

## Tests
Lancer tous les tests :

```bash
dotnet test Library.sln
```

- Unit : `tests/Library.Application.UnitTests`
- Intégration : `tests/Library.WebApi.IntegrationTests`
  - `WebApplicationFactory`
  - DB SQLite in-memory

## Idées d’amélioration (si tu veux aller plus loin)
- Ajouter des migrations EF Core et un workflow CI (build + test) GitHub Actions
- Ajouter pagination/filtrage/tri “propres” sur les listes (authors/books/loans/reservations)
- Ajouter une vraie gestion des copies disponibles (stratégie de sélection, files d’attente de réservation)
- Ajouter rate limiting / observabilité (OpenTelemetry)

## Licence
À définir (MIT recommandé pour un template).