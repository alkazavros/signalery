# Signalery

Signalery is a full-stack application for musicians, guitarists, producers, and audio
engineers to store and share audio-equipment settings. It replaces scattered photos
and notes with searchable presets built from a shared device catalog.

A preset combines an ordered chain of devices with their parameter values. Signalery
records settings; it does not process audio or control connected hardware.

## Current status

The full-stack MVP is implemented, including the React interface, backend API, Docker
environments, and CI checks. Production VPS deployment and automated CD are not yet
complete. Production configuration is present but awaits deployment verification.

## Main features

- Explore published presets with search, tags, device filters, sorting, and pagination.
- Inspect another creator's preset and device settings in a read-only view.
- Register and sign in to save, edit, delete, publish, and unpublish personal presets.
- Build linear signal chains: add devices, reorder them with buttons, and edit numeric,
  boolean, and enum parameters.
- Manage the shared device catalog and parameter definitions through administrator tools.
- Keep unpublished presets visible only to their owner and administrators.

## Tech stack

| Area | Technologies |
| --- | --- |
| Backend | C#, .NET 8, ASP.NET Core Web API, FluentValidation, JWT bearer authentication, Swagger |
| Frontend | React, TypeScript, Vite, React Router, TanStack Query, Axios, React Hook Form, Zod |
| Persistence | PostgreSQL 16 with Entity Framework Core; MongoDB 7 |
| Infrastructure | Docker Compose, multi-stage Dockerfiles, Nginx; production HTTPS/Certbot configuration |
| Quality | xUnit, Moq, ESLint, TypeScript build checks, GitHub Actions |

## Architecture overview

The React SPA calls relative `/api` endpoints through a development proxy or Nginx.
The ASP.NET Core API uses application services, validators, and repositories inside
one project. PostgreSQL stores users and roles; MongoDB stores shared device definitions
and nested preset documents.

```text
frontend/                    React application, organized by feature
backend/Signalery.Api/        API, application, domain, and infrastructure folders
backend/Signalery.Api.Tests/  Backend unit tests
backend/Signalery.sln         Backend solution
```

See the [project overview](docs/project-overview.md) for workflows, routes, access rules,
and infrastructure, and [technical decisions](docs/decisions.md) for design rationale.

## Running locally

### Prerequisites and configuration

Install Git and Docker with Docker Compose v2, and start the Docker engine. The local
stack builds both applications and supplies PostgreSQL and MongoDB; host installations
of .NET and Node.js are not required for this path.

From the repository root, copy the tracked template to a new local file. Do not overwrite
an existing environment file:

```bash
cp .env.example .env.local
```

In PowerShell, use `Copy-Item .env.example .env.local` instead. Edit your copy and set
`POSTGRES_PASSWORD`, `SECRET_KEY`, `ADMIN_EMAIL`, and `ADMIN_PASSWORD`; keep
`ADMIN_USERNAME=admin` or choose another username. Use your own local credentials and
a randomly generated JWT secret of at least 32 characters. Do not commit the file.

Keep the template's container addresses and database names for the Compose setup:

```dotenv
MONGO_CONNECTIONSTRING=mongodb://mongo:27017
MONGO_DBNAME=signalery
POSTGRES_HOST=postgres
POSTGRES_PORT=5432
POSTGRES_DB=signalery_auth
POSTGRES_USER=postgres
```

Compose maps these values to the API's `MongoDb`, `Postgres`, and `Jwt` configuration
sections. `SECRET_KEY` supplies `Jwt__SecretKey`; `ADMIN_*` values configure the seeder.

### Start the local stack

```bash
docker compose --env-file .env.local -f docker-compose.yml up --build
```

Ports 80, 8080, 5432, and 27017 must be available. Open [the application](http://localhost/)
and [Development Swagger UI](http://localhost:8080/swagger/index.html). Sign in with the
administrator account configured above, or register a regular account.

Startup waits for database health checks, runs the catalog/admin seeder, and then starts
the API. API initialization applies PostgreSQL migrations and creates MongoDB indexes.
The local API runs in Development and also seeds development data. Database contents
persist in named volumes. See [startup details](docs/project-overview.md#initialization-and-seeding).

To stop this local stack while retaining its database volumes:

```bash
docker compose --env-file .env.local -f docker-compose.yml down
```

For frontend development, Vite's `/api` proxy targets `https://localhost:7285`. Running
outside Docker requires a configured local API, databases, and a trusted development
HTTPS certificate; container hostnames such as `postgres` and `mongo` do not resolve
as host-machine database addresses.

## Tests and quality checks

For host-based checks, install the .NET 8 SDK and Node.js/npm. Frontend CI uses Node 20;
the frontend Docker build uses Node 22. The dependency manifests and lockfile define
the project dependencies.

From `backend/`:

```bash
dotnet restore
dotnet build --no-restore --configuration Release
dotnet test --no-build --configuration Release --verbosity normal
dotnet format --verify-no-changes --no-restore
```

From `frontend/`:

```bash
npm ci
npm run lint
npm run build
```

Backend unit tests exercise application services, validation, preset consistency, and
exception handlers. Frontend verification consists of linting and a TypeScript/Vite
production build; there is no frontend automated test suite. Separate GitHub Actions
workflows run these checks for relevant pushes and pull requests to `develop` and `main`.

## Scope and next steps

Advanced routing, drag-and-drop editing, audio processing, favorites, comments, device
versioning, refresh tokens, and email confirmation are not implemented. The next
operational milestone is a verified VPS deployment, followed by automated CD.
