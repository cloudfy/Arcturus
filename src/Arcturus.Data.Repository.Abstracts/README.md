# Arcturus.Repository.Abstracts

[![NuGet](https://img.shields.io/nuget/dt/Arcturus.Repository.Abstracts.svg)](https://www.nuget.org/packages/Arcturus.Repository.Abstracts)
[![NuGet](https://img.shields.io/nuget/vpre/Arcturus.Repository.Abstracts.svg)](https://www.nuget.org/packages/Arcturus.Repository.Abstracts)

---

Arcturus.Repository.Abstracts is a .NET library that provides a set of abstractions for implementing robust, flexible, and testable data access layers using the repository and specification patterns. It enables developers to define generic, asynchronous, and strongly-typed repositories for any entity type, supporting advanced querying, projection, and entity management scenarios. The package targets .NET 10.

## Installation

Install the package via NuGet Package Manager or the .NET CLI:

```bash
dotnet add package Arcturus.Repository.Abstracts
```

Or, using the Package Manager Console:

```powershell
Install-Package Arcturus.Repository.Abstracts
```

## Prerequisites

- .NET SDK 10 or later

## Features

| Feature                        | Description                                                                                          |
|---------------------------------|------------------------------------------------------------------------------------------------------|
| Generic Repository Abstraction  | Provides `IRepository<T, TKey>` for CRUD operations, querying, and projection over any entity type.  |
| Asynchronous Operations         | Supports async methods for querying, adding, updating, and deleting entities.                        |
| LINQ Expression Support         | Enables flexible querying and projection using LINQ expressions.                                     |
| Specification Pattern           | Allows advanced querying via `ISpecification<T>` and `ISpecification<TEntity, TResult>`.             |
| Entity Abstraction              | Defines `IEntity<TKey>` for consistent entity identification.                                        |
| Projection and Ordering         | Supports result projection, ordering, limiting, and tracking options in queries.                     |
| Cancellation Support            | All async operations accept `CancellationToken` for cooperative cancellation.                        |

## Specification projections

`WithProjection` returns a new specification; capture and pass that value to retain its result type. For example, given an `IRepository<Membership, int> repository`, where `Membership` has an `Organization` navigation with a `Slug` string property:

```csharp
using Arcturus.Repository.Specification;

var source = new Specification<Membership>().Where(m => m.IsActive);
var projected = source
    .WithProjection(m => new OrganizationDto(m.Organization.Slug))
    .Include(m => m.Organization)
    .Specification;

OrganizationDto? membership = await repository.FindOne(projected, cancellationToken: cancellationToken);

var anonymous = source
    .WithProjection(m => new { m.Organization.Slug })
    .Include(m => m.Organization)
    .Specification;
var memberships = repository.FindMany(anonymous); // IAsyncEnumerable of the anonymous type

public record OrganizationDto(string Slug);
```

Includes added after `WithProjection` apply to the projected copy, not the original. `Include`, `ThenInclude`, and `AndInclude` preserve the projection through the builder's `Specification` property. Passing the original or upcasting the projected specification to `ISpecification<Membership>` selects the entity-returning overload. A projected specification without a selector (for example after `ClearProjection`) throws `InvalidOperationException`. Projection expressions must be supported by the configured query provider.

## Documentation

For detailed documentation, visit [Arcturus Wiki](https://github.com/cloudfy/Arcturus/wiki).

## License

This project is licensed under the [MIT License](LICENSE) - see the [LICENSE](LICENSE) file for details.

## Support

If you encounter issues or have questions, please file an issue on the [GitHub Issues page](https://github.com/cloudfy/Arcturus/issues).

