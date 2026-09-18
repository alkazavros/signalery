# Project Overview

## Idea

PresetShare is a web application for musicians, guitarists, producers, and audio engineers who want to store, manage, and share settings for audio equipment.

The application focuses on structured presets for devices such as guitar pedals, amplifiers, studio processors, multi-effects units, and software plugins.

## Problem

Musicians often store equipment settings as photos, screenshots, notes, or scattered project files. This makes presets hard to search, edit, reuse, compare, and share with other users.

Different devices also have different parameter sets, so a rigid one-size-fits-all relational model is not a good fit for the main preset data.

## Solution

PresetShare provides structured preset storage based on a shared device catalog.

Users can create presets, assign device parameter values, keep presets private, or publish them for public browsing. The API also supports search, filtering, sorting, and pagination for device and preset catalog screens.

## Main Roles

- **Guest**: can browse the public device catalog and published presets.
- **User**: can register, log in, create presets, edit own presets, publish/unpublish own presets, and delete own presets.
- **Admin**: can manage the shared device catalog and access admin preset listing.

## Current MVP Scope

The current backend MVP includes:

- Device catalog API.
- User registration and login.
- JWT authentication.
- Role-based authorization.
- Admin-only device catalog management.
- Preset CRUD.
- Publishing and unpublishing presets.
- Public preset browsing.
- Current user preset management.
- Admin preset listing.
- Search, filtering, sorting, and pagination for devices and presets.
- MongoDB persistence for devices and presets.
- PostgreSQL + EF Core persistence for users/auth data.
- FluentValidation-based validation.
- Centralized error handling with `ProblemDetails`.
- CORS configuration for frontend integration.
- GitHub Actions CI pipeline.
- Unit tests for core backend behavior.

## Out of Scope for Current MVP

The following features are intentionally postponed:

- Complex signal chains.
- Drag-and-drop preset editor.
- Parallel routing / advanced chain graph.
- Likes and favorites.
- Comments.
- Subscriptions.
- Moderation workflow for user-submitted devices.
- Device versioning.
- File/image uploads.
- AI recommendations.
- Import from external preset formats.
- Refresh tokens and email confirmation.
- Production deployment.

## Backend Architecture

The backend uses a pragmatic layered structure inside a single ASP.NET Core Web API project.

Main folders:

```text
PresetShare.Api
├── Application
│   ├── Auth
│   ├── Devices
│   ├── Presets
│   ├── Users
│   └── Common
├── Domain
│   ├── Devices
│   ├── Presets
│   └── Users
├── Infrastructure
│   ├── Auth
│   └── Persistence
│       ├── Mongo
│       └── Sql
├── Controllers
├── ErrorHandling
└── Extensions
```

Typical request flow:

```text
Controller → Service → Validator / Consistency Validator → Repository → Database
```

## Persistence

The project uses a hybrid persistence model.

### MongoDB

Used for:

- Devices.
- Presets.

Reason: device and preset data is document-oriented and contains flexible nested structures such as parameters, preset devices, parameter values, and tags.

### PostgreSQL

Used for:

- Users.
- Authentication-related data.
- Role information.

Reason: user/auth data fits a relational model and is handled through Entity Framework Core.

## API Summary

### Auth

```http
POST /api/auth/register
POST /api/auth/login
```

### Devices

```http
GET    /api/devices
GET    /api/devices/{id}
POST   /api/devices
PUT    /api/devices/{id}
DELETE /api/devices/{id}
```

Notes:

- Device read endpoints are public.
- Device write endpoints are admin-only.
- Device list endpoint supports search, filtering, sorting, and pagination.

### Presets

```http
GET    /api/presets
GET    /api/presets/my
GET    /api/presets/admin
GET    /api/presets/{id}
POST   /api/presets
PUT    /api/presets/{id}
DELETE /api/presets/{id}
POST   /api/presets/{id}/publish
POST   /api/presets/{id}/unpublish
```

Notes:

- `GET /api/presets` returns published public presets.
- `GET /api/presets/my` returns presets of the current authenticated user.
- `GET /api/presets/admin` is admin-only.
- Preset list endpoints support search, filtering, sorting, and pagination.
- Private presets are visible only to their owner or admin.

## Project Status

## Current Phase

Backend MVP polish is complete enough to start frontend development.

The next major stage is React frontend implementation.

## Completed

- Initial project documentation.
- Git repository setup.
- ASP.NET Core Web API backend structure.
- Device domain model and device catalog API.
- MongoDB infrastructure and seed data.
- Preset domain model and preset API.
- User registration and login.
- PostgreSQL + EF Core auth persistence.
- JWT authentication.
- Role-based authorization.
- Admin-only device catalog write access.
- Public/private preset access rules.
- Search/filtering/sorting/pagination for devices.
- Search/filtering/sorting/pagination for presets.
- MongoDB indexes initialization.
- Global exception handling with `ProblemDetails`.
- CORS configuration.
- CI pipeline.
- Unit tests.
- Startup/Program.cs refactoring.
- Basic backend documentation update.

## In Progress

- Documentation pass before frontend development.

## Next

- Start React frontend.
- Implement login/register UI.
- Implement public preset browsing.
- Implement device catalog page.
- Implement current user preset management.
- Implement create/edit preset forms.

## Blocked

- None.
