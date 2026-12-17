# Enterprise Banking Integration Platform (EBIP)

An enterprise-grade reference project focused on secure financial workflows, corporate credit origination, and integration with external services using modern .NET and Microsoft Azure technologies.

## Project Objectives

- Demonstrate enterprise backend development with .NET 10.
- Apply Clean Architecture, SOLID principles, DDD, and CQRS.
- Implement secure cloud integrations and identity management.
- Design reliable asynchronous messaging workflows.
- Demonstrate automated testing and CI/CD practices.

## Current Implementation

- .NET 10 solution foundation.
- Clean Architecture project structure.
- ASP.NET Core Web API with OpenAPI support.
- xUnit testing infrastructure.

## Planned Technology Stack

| Category | Technologies |
|---|---|
| Backend | C#, .NET 10, ASP.NET Core Web API |
| Architecture | Clean Architecture, DDD, CQRS, SOLID |
| Persistence | SQL Server, Entity Framework Core, Dapper |
| Cloud | Microsoft Azure |
| Security | Azure Key Vault, Microsoft Entra ID, Managed Identity, OAuth 2.0, JWT |
| Messaging | Azure Service Bus |
| Caching | Redis |
| Integration | REST APIs, resilient HTTP clients |
| Testing | xUnit, Moq, Coverlet |
| DevOps | Azure DevOps Pipelines, GitHub, Docker |
| Frontend | Angular |

## Solution Structure

- `src/EnterpriseBankingIntegration.Domain` — Business rules and domain models.
- `src/EnterpriseBankingIntegration.Application` — Use cases and application contracts.
- `src/EnterpriseBankingIntegration.Infrastructure` — Persistence and external integrations.
- `src/EnterpriseBankingIntegration.Api` — HTTP endpoints and application composition.
- `tests/EnterpriseBankingIntegration.UnitTests` — Automated unit tests.

## Business Scenario

The platform models a fictional corporate credit origination workflow, integrating financial assessments, identity services, notifications, document repositories, and external institutional platforms.

## Project Status

Under active development.

## Disclaimer

This project is an independent educational and professional portfolio initiative. All business scenarios, institutions, and financial data are fictional.