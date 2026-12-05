# Project Overview

## Idea

Signalery is a web application for musicians, guitarists, producers, and audio engineers
who want to store, manage, and share settings for guitar pedals, amplifiers, studio
processors, multi-effects units, and software plugins represented in a shared catalog.

## Problem

Equipment settings are often stored as photos, screenshots, notes, or scattered project
files. This makes presets difficult to search, edit, reuse, and share. Devices also have
different parameter sets, making a single rigid table structure awkward for preset data.

## Solution

Signalery stores structured presets containing ordered device instances and typed values.
Users can keep their presets private or publish them for others to inspect. The visual
signal chain represents settings and device order only: there is no audio processing,
hardware synchronization, or external preset-file import.

## Main Roles

| Role | Implemented capabilities |
| --- | --- |
| Guest | Browse and inspect public presets; browse devices in the editor's catalog dialog; begin a new chain, with sign-in required to save |
| User | Register/sign in; create, edit, delete, publish, and unpublish own presets; search and filter a personal collection |
| Admin | User capabilities plus device catalog management; API access to all presets, including private ones |

Admin preset listing is API-only: the administration UI manages devices, not preset
moderation. Admins can read another user's private preset but cannot edit, delete, or
change its publication status. Those operations require ownership.

## Current MVP Scope

### Public browsing and personal presets

The public catalog offers grid/list views, search, tag and device filters, creator
filtering, sorting, and pagination. Selecting a preset opens the editor route in
read-only mode for non-owners. A creator link filters the public catalog by user ID;
there is no separate public-profile page.

The profile page displays the signed-in account and its presets, with search,
published/unpublished filters, pagination, publication toggles, and deletion confirmation.
It is a personal collection, not an account-settings editor.

### Linear signal-chain editor

Users add catalog devices with default parameter values, select a device to edit its
controls, move it left/right, or remove it. Numeric, boolean, and enum controls reflect
the device definition. Preset details include a name, description, tags, and publication
flag. Existing presets are ordered by position; the editor renumbers positions after
chain changes. Saving creates or updates the full preset.

### Shared device catalog

Administrators can search and filter the catalog, create/edit definitions, and delete
unused devices. Definitions include brand, model, type, form factor, and typed parameters.
Normal API update/delete operations return a conflict when a device is referenced by a
preset. Public device reads are available through the API and editor dialog; there is
no standalone public device-catalog route.

## Out of Scope for Current MVP

- Parallel routing, advanced chain graphs, drag-and-drop editing, and audio processing.
- Likes, favorites, comments, subscriptions, and AI recommendations.
- User-submitted device moderation and device versioning.
- File/image uploads and import from external preset formats.
- Refresh tokens, email confirmation, and password-reset workflows.

Production deployment and automated CD remain pending operational work, although their
supporting Docker and HTTPS configuration is already present.

## Backend Architecture

`backend/Signalery.Api` is a single ASP.NET Core Web API project with pragmatic layers
represented by folders:

| Folder | Responsibility |
| --- | --- |
| `Controllers` | HTTP routes, request binding, and endpoint authorization |
| `Application` | Auth/device/preset services, DTOs, validation, and repository interfaces |
| `Domain` | Users, devices, presets, and typed parameter models |
| `Infrastructure` | JWT/current-user services, PostgreSQL/EF Core and MongoDB repositories, seeders |
| `ErrorHandling` | Centralized exception handlers and ProblemDetails construction |
| `Extensions` | Dependency registration, startup initialization, CLI commands, and middleware setup |

`Program.cs` composes these areas. Controllers delegate to application services, which
coordinate validation, ownership checks, and repository operations. Layers are folders,
not separate assemblies. The companion `Signalery.Api.Tests` project contains unit tests.

## Frontend Architecture

`frontend/src/features` groups auth, preset browsing, editor, profile, device display,
and administration code. `api` contains Axios integration, `schemas` contains Zod
schemas and inferred types, and `shared` contains reusable layout/UI components.

React Router defines these application routes:

| Route | Purpose |
| --- | --- |
| `/` | Public preset browsing |
| `/presets/new` | New preset editor; saving requires sign-in |
| `/presets/:id/edit` | Owner editing or read-only inspection, subject to API visibility |
| `/profile` | Signed-in user's collection or sign-in prompt |
| `/admin` | Administrator tools entry point |
| `/admin/devices` | Administrator device list |
| `/admin/devices/new` | Create a device definition |
| `/admin/devices/:id/edit` | Edit a device definition |

Unknown routes display a not-found view. Login and registration use dialogs rather than
separate routes. Client-side admin guards control navigation; API authorization remains
the enforcement boundary.

TanStack Query manages fetched server data, mutations, and cache invalidation. React
state handles local interactions, and React Hook Form with Zod handles forms. API
wrappers parse request and response data with Zod. Client validation does not replace
backend validation; the registration form now mirrors the backend password rules.

Axios uses relative `/api` URLs and attaches the stored bearer token. Vite proxies these
requests to `https://localhost:7285` during development; container Nginx proxies to
`backend:8080`. No separate frontend API-base environment variable is used.

## Persistence

### MongoDB

MongoDB stores device definitions and preset documents because their parameter lists,
values, device instances, and tags fit nested document structures. Numeric, boolean,
and enum definitions have corresponding typed preset values. A preset stores device
references and positions rather than a versioned snapshot of every catalog definition.

### PostgreSQL

PostgreSQL with Entity Framework Core stores users, password hashes, and role information.
These records benefit from relational constraints; email and username have unique
indexes. Presets reference user IDs across the storage boundary, without a relational
foreign key spanning the two databases.

## Authentication, Validation, and Errors

Registration and login return a JWT access token and account information. Passwords
are hashed using ASP.NET Core's password hasher. JWT validation checks issuer, audience,
signature, and lifetime. The configured access-token lifetime is 60 minutes.

The SPA stores the auth response under `signalery-auth` in `localStorage`, listens for
auth/storage changes, and clears stored auth after an API 401. Explicit sign-out also
clears the query cache. There is no refresh flow or proactive token-expiry timer; users
may see a sign-in state until an expired token is rejected by the API.

Services enforce ownership and catalog consistency. Private preset reads by anyone
other than the owner or an admin return 404. Authenticated non-owner mutation attempts
return 403. Device writes additionally require the `AdminOnly` policy.

FluentValidation checks request structure and query constraints. Preset consistency
validation checks referenced devices, submitted parameter keys and types, numeric bounds,
and enum options against catalog definitions. Frontend schemas provide earlier feedback
but do not reproduce every backend constraint.

Centralized exception handlers cover validation, authorization-related service errors,
missing resources, conflicts, database errors, and unexpected failures. Custom
ProblemDetails responses include request context such as `traceId` and `method`;
validation responses include field errors. Framework-generated responses are not
necessarily identical to these custom exception responses.

## API Summary

Swagger UI is enabled in Development. The following summary complements it rather than
reproducing the complete request/response contract.

### Auth

| Method | Route | Access |
| --- | --- | --- |
| POST | `/api/auth/register` | Public |
| POST | `/api/auth/login` | Public |

### Devices

| Method | Route | Access |
| --- | --- | --- |
| GET | `/api/devices` | Public |
| GET | `/api/devices/{id}` | Public |
| POST | `/api/devices` | Admin |
| PUT | `/api/devices/{id}` | Admin; device must not be referenced by presets |
| DELETE | `/api/devices/{id}` | Admin; device must not be referenced by presets |

Device lists support search, brand/model/type/form-factor filters, sorting, and pagination.

### Presets

| Method | Route | Access |
| --- | --- | --- |
| GET | `/api/presets` | Public; published presets only |
| GET | `/api/presets/my` | Authenticated user's own presets |
| GET | `/api/presets/admin` | Admin; all presets, API-only listing |
| GET | `/api/presets/{id}` | Public if published; otherwise owner/admin |
| POST | `/api/presets` | Authenticated user |
| PUT | `/api/presets/{id}` | Owner |
| DELETE | `/api/presets/{id}` | Owner |
| POST | `/api/presets/{id}/publish` | Owner |
| POST | `/api/presets/{id}/unpublish` | Owner |

Preset lists support search, tag/device filters, sorting, and pagination. Public/admin
lists accept a user filter; personal/admin lists accept a publication-state filter.
Save requests can also set publication status. Updates use full save DTOs, not PATCH.

## Infrastructure and Quality

### Local and production environments

The backend Dockerfile publishes the .NET API; the frontend Dockerfile builds the SPA
with Node 22 and serves its static output through Nginx. Nginx falls back to `index.html`
for client routes and forwards `/api/` requests to the API.

| Configuration | Behavior |
| --- | --- |
| `docker-compose.yml` | Frontend on port 80, API on 8080, PostgreSQL on 5432, MongoDB on 27017; API in Development |
| `docker-compose.prod.yml` | Nginx on 80/443; API and databases have no published host ports; API in Production; Certbot renewal service |

Both environments use database health checks, named database volumes, and a one-shot
`backend-seeder`. The backend waits for healthy databases and successful seeder completion.
The frontend depends on backend startup, without a backend readiness health check.
The local and production Compose files use separate volume keys and networks.

Production Nginx configures HTTP-to-HTTPS redirection and an ACME challenge location.
It expects an existing certificate under the configured domain's certificate directory;
the Certbot loop renews certificates, not initial issuance. Initial certificate setup,
proxy behavior, renewal/reload behavior, and deployment recovery still require VPS
verification. This configuration is not evidence of an operational deployment.

### Initialization and seeding

Every API invocation first applies PostgreSQL migrations and initializes MongoDB indexes.
Development mode then seeds development users, devices, and presets. Initialization
also occurs before CLI command dispatch, so seed commands require both databases.

Compose runs `--seed-device-catalog` followed by `--seed-admin` in Production mode before
starting the API. Catalog seeding replaces/upserts definitions by ID from the bundled
catalog JSON; it writes directly to MongoDB rather than using the API's referenced-device
update protection. Admin seeding uses `ADMIN_EMAIL`, `ADMIN_USERNAME`, and `ADMIN_PASSWORD`.
It skips creation if any admin or the supplied email already exists; it does not reset
credentials or promote an existing account.

### Tests and CI

xUnit/Moq tests cover auth/device/preset services, device/preset validators, preset
consistency, and exception handlers. There is no database integration or browser
end-to-end test suite in the repository. Frontend quality checks are ESLint and
`tsc -b && vite build`.

Separate GitHub Actions workflows run on relevant path changes for pushes and pull
requests to `develop` and `main`. Backend CI uses .NET 8 for restore, Release build,
unit tests, and formatting verification. Frontend CI uses Node 20 for `npm ci`, lint,
and build. These workflows do not deploy the application or exercise the Compose stack.
See the [README commands](../README.md#tests-and-quality-checks).

## Project Status

The full-stack MVP, rebranding, and pre-deployment maintenance are implemented. Recent
maintenance aligned EF Core Relational dependencies, frontend registration-password
validation, and the featured catalog chain, and updated frontend lockfile dependencies.
Production VPS deployment and automated CD are not complete. Screenshots and a verified
production URL will be added separately after deployment.
