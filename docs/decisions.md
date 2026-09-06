# Technical Decisions

## 001. Use hybrid SQL + MongoDB storage

Status: Accepted

Decision:
Use SQL Server for users and authentication data. Use MongoDB for devices and presets.

Reason:
User data is relational and requires consistency. Device and preset data is more flexible because different audio devices can have different parameter sets.

Alternatives considered:
- SQL-only model
- MongoDB-only model

## 002. Start without complex signal chains

Status: Accepted

Decision:
The first version of presets will focus on devices and preset data. Complex signal chains will be added later.

Reason:
Signal chains are an important feature, but implementing them too early can increase complexity. The project should first deliver a working MVP.

## 003. Use vertical slice development

Status: Accepted

Decision:
Develop the project feature by feature, from backend to frontend, instead of designing the entire system upfront.

Reason:
This helps produce working results faster and reduces the risk of overengineering.

## 004. Use folders-as-layers for the initial backend

Status: Accepted

Decision:
Use one ASP.NET Core Web API project with folders for Application,
Domain, and Infrastructure responsibilities.

Reason:
The MVP is relatively small, so separate class library projects would
add unnecessary complexity.

Possible future change:
Extract layers into separate projects if the backend grows.

## 005. Use role-based access for catalog and preset management

Status: Accepted

Decision:
Add user roles to support basic authorization rules in the MVP.
Regular users can create and manage their own presets.
Admin users can manage shared catalog data and access all presets,
including unpublished presets.

Reason:
Devices are treated as shared catalog data, not user-owned resources.
Allowing every user to create, update, or delete catalog devices could
pollute the catalog and break presets created by other users.

Role-based access keeps the MVP model simple:

* users own presets;
* admins manage the shared device catalog;
* public access is limited to published presets;
* private presets are accessible only to their owner or an admin.

This avoids adding more complex device ownership, moderation, approval,
or user-submitted catalog workflows at the current stage.

Possible future change:
Add a moderation workflow for user-submitted devices, or introduce
user-owned custom devices if the application needs users to create
private device definitions.
