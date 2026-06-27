# EShop Project Context

## Overview

This repository is a `.NET 10` Web API built with a Clean Architecture style. The solution is organized into separate projects for domain logic, application use cases, infrastructure concerns, and the API/presentation layer.

The current implementation already shows the intended architecture clearly, even though the functional surface area is still small. The `Customers` feature is the main completed vertical slice and demonstrates the project's conventions end to end.

## Solution Structure

The solution file is [EShopCleanArcht.slnx](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht.slnx) and contains these projects:

- `EShop.Domain`
- `EShop.Application`
- `EShop.Infrastructure`
- `EShop.WebApi`
- `Shared_Config`

### `EShop.Domain`

The domain project contains the core business entities and no external package dependencies.

Key files:

- [BaseEntity.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Domain\Entities\BaseEntity.cs)
- [Customer.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Domain\Entities\Customers\Customer.cs)
- [Order.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Domain\Entities\Orders\Order.cs)
- [OrderItems.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Domain\Entities\Orders\OrderItems.cs)
- [Payment.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Domain\Entities\Payments\Payment.cs)
- [Product.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Domain\Entities\Products\Product.cs)

Current domain characteristics:

- Entities inherit from `BaseEntity`
- `BaseEntity` creates a `Guid` automatically and includes `IsActive` and `IsDeleted`
- Relationships exist between customers, orders, payments, products, and order items
- The domain model is currently mostly data-centric rather than behavior-rich

### `EShop.Application`

The application project contains:

- use cases
- commands and queries
- DTOs
- validation
- MediatR handlers
- abstractions for repositories and unit of work

Key files:

- [ServiceCollectionExtensions.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\ServiceCollectionExtensions.cs)
- [ValidationBehavior.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Common\Behaviors\ValidationBehavior.cs)
- [IGenericRepository.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Common\GenericRepository\IGenericRepository.cs)
- [IUnitOfWork.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Common\UnitOfWork\IUnitOfWork.cs)

Main patterns in this layer:

- MediatR is the application entry point for business use cases
- FluentValidation validators are auto-registered from the assembly
- A MediatR pipeline behavior runs validation before handlers execute
- DTO mapping is done manually inside handlers

### `EShop.Infrastructure`

The infrastructure project implements external concerns such as:

- Entity Framework Core
- SQL Server persistence
- generic repository implementation
- unit of work implementation
- JWT authentication integration with Keycloak

Key files:

- [Persistence\ServiceCollectionExtensions.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Persistence\ServiceCollectionExtensions.cs)
- [AppDbContext.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Persistence\AppDbContexts\AppDbContext.cs)
- [GenericRepository.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Persistence\Repositories\Generic\GenericRepository.cs)
- [UnitOfWork.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Persistence\UnitOfWorks\UnitOfWork.cs)
- [AuthenticationExtensions.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Authentication\AuthenticationExtensions.cs)

Persistence conventions:

- SQL Server is configured through `EShopConn`
- `AppDbContext` exposes `DbSet`s for all current entities
- EF Core entity configurations are stored under `Persistence\EntityConfigurations`
- `ApplyConfigurationsFromAssembly` is used to load mappings

### `EShop.WebApi`

The API project is the presentation layer. It is intentionally thin and mainly responsible for:

- startup and dependency injection
- controller endpoints
- authentication/authorization middleware
- Swagger/OpenAPI configuration

Key files:

- [Program.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht\Program.cs)
- [CustomersController.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht\Controllers\CustomersController.cs)
- [SwaggerExtensions.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht\SwaggerExtensions.cs)

### `Shared_Config`

This project currently appears to be a placeholder and does not yet contain meaningful implementation.

## Startup and Composition Root

The application starts in [Program.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht\Program.cs).

The main registrations are:

- `AddKeyCloakAuthentication(builder.Configuration)`
- `AddControllers()`
- `AddSwaggerDocumentation(builder.Configuration)`
- `AddPersistence(builder.Configuration)`
- `AddApplication()`

The HTTP pipeline is:

1. build app
2. enable Swagger in development
3. redirect HTTP to HTTPS
4. enable authentication
5. enable authorization
6. map controllers

This keeps the API layer light and pushes business behavior into the application layer.

## Request Flow

The primary request flow in this codebase is:

`HTTP request -> Controller -> MediatR request -> ValidationBehavior -> Handler -> Repository/UnitOfWork -> AppDbContext -> SQL Server`

This is the main Clean Architecture flow currently in use.

## Implemented Feature Slice: Customers

The `Customers` feature is the clearest example of the project's vertical slice design.

### API layer

[CustomersController.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht\Controllers\CustomersController.cs) exposes:

- `POST /api/customers`
- `PUT /api/customers`
- `DELETE /api/customers/{id}`
- `GET /api/customers/{id}`
- `GET /api/customers`

The controller:

- is protected with `[Authorize]`
- uses role-based authorization such as `admin` and `customer`
- delegates all work to MediatR
- contains little business logic

### Application layer

Customer use cases are organized under [EShop.Application\Customers](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Customers).

Implemented commands and queries:

- `CreateCustomerCommand`
- `UpdateCustomerCommand`
- `DeleteCustomerCommand`
- `GetCustomerByIdQuery`
- `GetCustomersQuery`

Important files:

- [CreateCustomerCommand.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Customers\Commands\CreateCustomer\CreateCustomerCommand.cs)
- [CreateCustomerCommandHandler.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Customers\Commands\CreateCustomer\CreateCustomerCommandHandler.cs)
- [CreateCustomerCommandValidator.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Customers\Commands\CreateCustomer\CreateCustomerCommandValidator.cs)
- [UpdateCustomerCommand.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Customers\Commands\UpdateCustomer\UpdateCustomerCommand.cs)
- [UpdateCustomerCommandHandler.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Customers\Commands\UpdateCustomer\UpdateCustomerCommandHandler.cs)
- [UpdateCustomerCommandValidator.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Customers\Commands\UpdateCustomer\UpdateCustomerCommandValidator.cs)
- [DeleteCustomerCommand.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Customers\Commands\DeleteCustomer\DeleteCustomerCommand.cs)
- [DeleteCustomerCommandHandler.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Customers\Commands\DeleteCustomer\DeleteCustomerCommandHandler.cs)
- [GetCustomerByIdQuery.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Customers\Queries\GetCustomerById\GetCustomerByIdQuery.cs)
- [GetCustomerByIdHandler.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Customers\Queries\GetCustomerById\GetCustomerByIdHandler.cs)
- [GetCustomersQuery.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Customers\Queries\GetCustomers\GetCustomersQuery.cs)
- [GetCustomersHandler.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Customers\Queries\GetCustomers\GetCustomersHandler.cs)
- [CustomerDto.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Application\Customers\Dtos\CustomerDto.cs)

### Infrastructure layer

Persistence is handled through:

- [GenericRepository.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Persistence\Repositories\Generic\GenericRepository.cs)
- [UnitOfWork.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Persistence\UnitOfWorks\UnitOfWork.cs)
- [AppDbContext.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Persistence\AppDbContexts\AppDbContext.cs)
- [CustomerConfiguration.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Persistence\EntityConfigurations\Customers\CustomerConfiguration.cs)

## Domain Model Summary

### Base entity

[BaseEntity.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Domain\Entities\BaseEntity.cs) provides:

- `Id`
- `IsActive`
- `IsDeleted`

### Aggregate-related entities

The current entities are:

- Customer
- Order
- OrderItems
- Payment
- Product

Relationships currently modeled:

- a customer has many orders
- an order belongs to one customer
- an order has many order items
- an order has many payments
- an order item belongs to one product

## Persistence Design

The EF Core setup is centered around [AppDbContext.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Persistence\AppDbContexts\AppDbContext.cs).

Entity configuration classes include:

- [BaseEntityConfiguration.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Persistence\EntityConfigurations\BaseEntityConfiguration.cs)
- [CustomerConfiguration.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Persistence\EntityConfigurations\Customers\CustomerConfiguration.cs)
- [OrderConfiguration.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Persistence\EntityConfigurations\Orders\OrderConfiguration.cs)
- [OrderItemsConfiguration.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Persistence\EntityConfigurations\Orders\OrderItemsConfiguration.cs)
- [PaymentConfiguration.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Persistence\EntityConfigurations\Payments\PaymentConfiguration.cs)
- [ProductConfiguration.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Persistence\EntityConfigurations\Products\ProductConfiguration.cs)

Notable persistence choices:

- delete behavior is explicitly configured in several relationships
- money values use decimal precision
- table names are explicitly mapped
- entity property length constraints align with validator intent in most places

## Authentication and Authorization

Authentication is configured in [AuthenticationExtensions.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Authentication\AuthenticationExtensions.cs).

Current auth approach:

- JWT bearer authentication
- Keycloak as identity provider
- role extraction from the `realm_access.roles` claim
- ASP.NET Core authorization attributes on controllers/actions

The customer controller currently uses role-based access control:

- `admin,customer` for create
- `admin` for update
- `admin` for delete
- `admin` for reads

## Swagger and API Documentation

Swagger is configured in [SwaggerExtensions.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht\SwaggerExtensions.cs).

Current setup includes:

- OpenAPI generation
- OAuth2 Authorization Code flow for Keycloak
- Swagger UI at the app root in development
- XML comments support if the XML file exists

## Configuration

Important runtime configuration lives in:

- [appsettings.json](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht\appsettings.json)
- [appsettings.Development.json](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht\appsettings.Development.json)
- [launchSettings.json](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht\Properties\launchSettings.json)

Configured external dependencies:

- SQL Server connection string via `EShopConn`
- local Keycloak realm and audience settings
- local development URLs

## Current Maturity Assessment

The repository is a strong starter architecture with clear separation of concerns, but it is still in an early implementation stage.

What is already in place:

- clean project separation
- MediatR request handling
- FluentValidation pipeline
- EF Core + SQL Server persistence
- Keycloak-based JWT authentication
- Swagger integration
- one complete customer slice

What is not yet mature:

- no test projects
- no exception handling middleware
- no standardized API error response model
- no feature slices yet for orders, payments, or products
- domain layer has limited business behavior
- some starter-template residue is still present

## Important Observations and Risks

### 1. Keycloak configuration casing mismatch

[AuthenticationExtensions.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShop.Infrastructure\Authentication\AuthenticationExtensions.cs) reads `KeyCloak`, while [SwaggerExtensions.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht\SwaggerExtensions.cs) reads `Keycloak`.

[appsettings.json](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht\appsettings.json) currently uses `Keycloak`.

That inconsistency is likely to cause authentication configuration issues.

### 2. Secrets are committed

[appsettings.json](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht\appsettings.json) currently contains:

- SQL Server credentials
- Keycloak client secret

These should be moved to safer configuration storage for any non-local workflow.

### 3. Namespace/folder mismatch in Application

The interfaces are physically stored under `Common`, but use namespaces under `EShop.Application.Interfaces.*`.

This does not break the code, but it makes the structure slightly harder to navigate.

### 4. Leftover template artifacts

The project still contains:

- [WeatherForecastController.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht\Controllers\WeatherForecastController.cs)
- [WeatherForecast.cs](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht\WeatherForecast.cs)
- [EShopCleanArcht.http](D:\Bilal\GitHub\CleanArchitectSetup\EShopCleanArcht\EShopCleanArcht\EShopCleanArcht.http) pointing to the weather endpoint

These look like initial template leftovers rather than part of the actual domain.

## Recommended Next Steps

Suggested priorities for continuing this project:

1. add global exception handling middleware
2. standardize API response and validation error formatting
3. fix the `Keycloak` vs `KeyCloak` configuration mismatch
4. move secrets out of committed configuration files
5. add test projects for application and API behavior
6. implement vertical slices for `Orders`, `Products`, and `Payments`
7. enrich the domain model with more business rules and invariants
8. remove starter-template files that are no longer needed

## Short Summary

This project is a good Clean Architecture starter for an e-commerce API on `.NET 10`. Its strongest implemented example is the `Customers` slice, which already demonstrates the intended controller-to-handler-to-repository flow. The structure is solid, but the solution is still early and would benefit most from error handling, tests, configuration cleanup, and additional feature slices.
