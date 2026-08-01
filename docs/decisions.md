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