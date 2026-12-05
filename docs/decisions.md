# Technical Decisions

These numbered decisions preserve the original backend MVP rationale. Current-status notes
distinguish later implementation changes from the historical reasoning. Entries 016 and 017 record
observed implementation choices, not reconstructed decision history.

## 001. Use hybrid PostgreSQL + MongoDB storage

Status: Accepted

Decision: Use PostgreSQL with Entity Framework Core for users and authentication data. Use
MongoDB for devices and presets.

Reason: User and authentication data is relational and benefits from EF Core, constraints, and a
traditional relational structure. Device and preset data is more flexible because different
audio devices can have different parameter sets and nested values.

Alternatives considered:

- SQL-only model.
- MongoDB-only model.
- Storing all preset data in a relational schema.

Consequences:

- The backend has two persistence mechanisms.
- MongoDB is used for flexible document-like catalog/preset data.
- PostgreSQL is used for user/auth data.

Current status / implementation evolution: The split remains implemented: PostgreSQL stores
users and roles, while MongoDB stores device definitions and presets. User IDs link records
across databases without a cross-database foreign key.

## 002. Start without complex signal chains

Status: Accepted

Decision: The first version of presets focuses on devices and preset data without complex
signal-chain editing.

Reason: Signal chains are important for the long-term product idea, but implementing them too
early would increase complexity. The project should first deliver a working MVP with catalog,
presets, users, and sharing.

Postponed:

- Complex signal chains.
- Parallel routing.
- Drag-and-drop chain editor.
- Processor/chain container abstraction.

Current status / implementation evolution: The frontend now implements a linear chain with typed
parameter controls and button-based device reordering. Parallel routing, drag-and-drop, and
processor/chain containers remain deferred. The chain represents settings, not audio processing.

## 003. Use vertical slice development

Status: Accepted

Decision: Develop the project feature by feature, from backend foundation toward frontend usage,
instead of designing the entire system upfront.

Reason: This helps produce working results faster, keeps the scope manageable, and reduces the
risk of overengineering.

Examples:

- Device catalog was implemented first.
- Presets were implemented after device catalog.
- Auth and authorization were added before frontend integration.
- Search/filtering/pagination were added when list endpoints became needed for frontend.

Current status / implementation evolution: The frontend now completes the catalog, preset, and
auth workflows. This remains a description of development approach, not a claim that the backend
uses a separate vertical-slice architectural framework.

## 004. Use folders-as-layers for the initial backend

Status: Accepted

Decision: Use one ASP.NET Core Web API project with folders for Application, Domain,
Infrastructure, Controllers, ErrorHandling, and Extensions.

Reason: The MVP is relatively small, so separate class library projects would add unnecessary
complexity. Folders-as-layers keep the code organized while preserving a simple project
structure.

Possible future change: Extract layers into separate projects if the backend grows
significantly.

Current status / implementation evolution: The backend still uses one API project plus a
unit-test project; layers have not been extracted into separate assemblies.

## 005. Use role-based access for catalog and preset management

Status: Accepted

Decision: Add user roles to support basic authorization rules in the MVP.

Regular users can create and manage their own presets. Admin users can manage shared catalog
data and access admin preset listing.

Reason: Devices are treated as shared catalog data, not user-owned resources. Allowing every
user to create, update, or delete catalog devices could pollute the catalog and break presets
created by other users.

Role-based access keeps the MVP model simple:

- users own presets;
- admins manage the shared device catalog;
- public access is limited to published presets;
- private presets are accessible only to their owner or an admin.

Possible future change: Add a moderation workflow for user-submitted devices, or introduce
user-owned custom devices if the application needs private device definitions.

Current status / implementation evolution: The admin UI manages devices. Listing all presets is
API-only, and admins may read private presets. Mutating a preset still requires ownership, even
for administrators.

## 006. Use JWT Bearer authentication

Status: Accepted

Decision: Use JWT Bearer Authentication for API access.

Reason: The backend is designed for a separate React frontend. JWT Bearer tokens are simple to
use for SPA-to-API communication and work well with role-based authorization.

Current behavior:

- Users can register and log in.
- Login/register return an access token.
- Protected endpoints require a valid bearer token.
- Admin-only endpoints require the admin role.

Possible future change: Add refresh tokens and email confirmation after the MVP frontend is
complete.

Current status / implementation evolution: The SPA stores the auth response in `localStorage`
under `signalery-auth`, attaches bearer tokens, and clears auth after HTTP 401. The configured
token lifetime is 60 minutes. Refresh tokens and email confirmation remain deferred despite the
completed frontend.

## 007. Store device catalog as admin-managed shared data

Status: Accepted

Decision: Device catalog entries are managed by admins. Regular users create presets based on
existing catalog devices.

Reason: Devices are shared definitions used by presets. If any user could freely modify or
delete devices, existing presets could become invalid or inconsistent.

Current behavior:

- Device read endpoints are public.
- Device create/update/delete endpoints are admin-only.
- Device update/delete is blocked when the device is referenced by presets.

Possible future change: Add user-submitted device suggestions or a moderation workflow.

Current status / implementation evolution: The normal API preserves this restriction. The
separate bootstrap catalog seeder directly replaces/upserts documents by ID and does not use the
service-level referenced-device guard.

## 008. Use unified save DTOs for create/update operations

Status: Accepted

Decision: Use unified save request DTOs where create and update payload shapes are the same.

Examples:

- `DeviceSaveRequest`
- `PresetSaveRequest`

Reason: For the current MVP, create and update operations use the same full-resource input
shape. Using a shared request model avoids duplication and keeps validators simpler.

Possible future change: Split create/update DTOs if the input requirements diverge later.

Current status / implementation evolution: The frontend also uses full save payloads for
create/update operations. Publication can be changed through a save request or the dedicated
publish/unpublish endpoints.

## 009. Separate basic validation from preset consistency validation

Status: Accepted

Decision: Use FluentValidation for basic request validation and a separate consistency validator
for preset-device compatibility checks.

Reason: Basic validation checks request shape, required fields, lengths, enum values, and simple
constraints. Preset consistency validation checks whether submitted preset values match the
referenced device definitions.

This keeps validators focused and avoids mixing structural validation with catalog-dependent
validation.

Current status / implementation evolution: Consistency checks verify referenced devices and
submitted keys, value types, numeric bounds, and enum options. Frontend Zod validation provides
earlier feedback; the backend remains authoritative. Registration-password rules have been
aligned between frontend and backend.

## 010. Use query-based list endpoints with pagination

Status: Accepted

Decision: Device and preset list endpoints support search, filtering, sorting, and pagination.

Reason: The frontend needs flexible list endpoints for catalog pages, public preset browsing,
profile pages, and user preset management. Loading all records at once is not suitable even for
an MVP.

Current behavior:

- Devices can be searched/filtered/sorted/paged.
- Public presets can be searched/filtered/sorted/paged.
- Current user presets can be searched/filtered/sorted/paged.
- Admin preset list can be searched/filtered/sorted/paged.

Current status / implementation evolution: Public browsing and personal collections now use
these endpoints. Admin device management is implemented in the UI, while admin preset listing
remains API-only.

## 011. Use centralized error handling with ProblemDetails

Status: Accepted

Decision: Use ASP.NET Core exception handlers and return consistent `ProblemDetails` responses.

Reason: Centralized error handling keeps controllers and services cleaner and provides a
consistent API error format.

Handled cases:

- validation errors;
- unauthorized access;
- forbidden access;
- not found resources;
- business conflicts;
- MongoDB-related errors;
- PostgreSQL-related errors;
- unexpected errors.

Current status / implementation evolution: Custom handlers include request context and
field-level validation errors. This does not imply that every framework-generated error has the
same custom response fields.

## 012. Keep startup configuration in extension methods

Status: Accepted

Decision: Keep `Program.cs` as a high-level composition root and move detailed startup
configuration into extension methods.

Reason: The startup configuration grew to include API services, auth, persistence, Swagger,
CORS, error handling, startup initialization, and pipeline configuration. Extension methods keep
related setup logic grouped and make `Program.cs` easier to read.

Current structure:

- API service registration.
- Application service registration.
- Authentication/authorization registration.
- Infrastructure registration.
- Swagger registration.
- CORS registration.
- Pipeline setup.
- Startup initialization.

Current status / implementation evolution: `Program.cs` remains the composition root.
Initialization runs before optional CLI seed commands and before the HTTP pipeline starts.

## 013. Initialize MongoDB indexes during application startup

Status: Accepted

Decision: Initialize MongoDB indexes as a startup task.

Reason: Indexes are part of the persistence setup, not seed data. They should exist whenever the
application runs against a MongoDB database.

Current behavior:

- Mongo indexes are initialized during startup.
- Development seed data is created only in Development environment.

Current status / implementation evolution: Startup also applies PostgreSQL migrations in every
environment. Development-only sample data is separate from explicit catalog/admin bootstrap
commands, which Compose runs in a Production-mode seeder. These commands still execute normal
initialization first.

## 014. Configure CORS explicitly for frontend integration

Status: Accepted

Decision: Configure CORS using an explicit allowed origins list.

Reason: The React frontend will run separately from the API during development and later may be
deployed to a different origin. Explicit CORS configuration allows browser requests from
approved frontend origins without allowing all origins.

Current behavior:

- Development origins are configured for local frontend development.
- Common settings keep CORS ready for deployment-specific origins.

Current status / implementation evolution: The SPA uses relative `/api` URLs through Vite during
development and Nginx in Docker. The explicit CORS policy remains available for configured
cross-origin clients. Production reverse-proxy behavior awaits deployment verification.

## 015. Keep advanced product features out of the backend MVP

Status: Accepted

Decision: Do not add likes, comments, favorites, moderation, advanced search, refresh tokens,
email confirmation, file uploads, or deployment-specific features before starting the frontend.

Reason: The current goal is to complete a portfolio-ready MVP and move to frontend
implementation. Adding more backend features now would delay the fullstack goal.

Possible future change: Add these features after the basic frontend is working.

Current status / implementation evolution: This was the original sequencing boundary. The React
MVP and Docker/Nginx/Certbot configuration are now implemented; advanced product features remain
deferred. Production deployment and automated CD are still pending.

## 016. Organize the frontend by feature with explicit data and form boundaries

Status: Observed implementation

The React/TypeScript frontend groups browsing, editing, auth, profile, and administration under
`features`, with shared UI, API wrappers, and schemas in separate folders. TanStack Query
manages server data and mutations; local React state manages interactions. React Hook Form and
Zod handle forms, and API wrappers validate payloads with Zod.

Observed consequences:

- Feature code owns its user workflow while sharing HTTP and UI utilities.
- Mutations invalidate relevant query caches rather than maintaining a second server-data store.
- Browser validation improves feedback but does not replace server validation or authorization.

No historical evaluation of alternative state/form libraries is recorded here.

## 017. Package the application with Docker and an Nginx entry point

Status: Observed implementation; production verification pending

Multi-stage Dockerfiles build the API and frontend. Compose defines databases, a bootstrap
seeder, the API, and Nginx serving the SPA and proxying `/api`. Production configuration adds
HTTPS certificate mounts and a Certbot renewal loop.

Observed consequences:

- The local stack can run without host installations of .NET, Node.js, or the databases.
- Database health and seeder completion govern API startup; named volumes retain data.
- Production requires initial certificate provisioning and verification of proxy and renewal behavior.
- CI checks source builds, tests, formatting, and linting; it does not provide automated CD.

These are current implementation choices. A successful production deployment and its operational
procedures have not yet been established.
