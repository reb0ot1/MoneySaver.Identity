# MoneySaver Identity repository overview

The authentication and account-lifecycle service for MoneySaver. It uses ASP.NET Core Identity and JWTs to register users, authenticate them, validate tokens, change passwords, and activate accounts.

## Main areas

- `MoneySaver.Identity`: HTTP API, identity controllers, JWT token generation/validation, startup, seeding, and service registration.
- `MoneySaver.Identity.Data`: ASP.NET Identity entities and EF Core identity data abstractions.
- `MoneySaver.Identity.Postgres`: PostgreSQL-specific identity database provider and migration integration.

## Important context

Registration and activation create the user configuration through the MoneySaver data API. Preserve the existing JWT claims and downstream configuration flow when changing authentication behavior.

Administrator provisioning is opt-in via secure configuration; existing credentials are not automatically rotated. See `MoneySaver.Identity\README.md` for bootstrap and existing-deployment precautions.

## Technology

.NET 9, ASP.NET Core Identity, Entity Framework Core, PostgreSQL and SQL Server provider integrations, JWT, Serilog, and OpenTelemetry.
