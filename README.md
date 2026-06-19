# GraphQLExample

A .NET 8 Web API that combines **GraphQL** (via **GraphQL.NET**) with traditional **REST** endpoints to serve department and employee data from a SQL Server database using **Dapper**. The project demonstrates how to build a GraphQL schema with queries for `employees` (list and by ID) alongside a REST API controller for the same data.

The architecture follows a layered pattern: **Repositories** (Dapper-based data access with a reusable base class supporting queries, multiple result sets, and transactions), **Services** (business logic layer), **DTOS** (data transfer objects), **GraphQL types and queries** (object graph types for Employee and Department), and **Controllers** (REST API fallback). The GraphQL endpoint is exposed at `/graphql` via `UseGraphQL<ISchema>()`.

## Technologies

- .NET 8
- C#
- GraphQL.NET
- Dapper 2.1.35
- AutoMapper 13.0.1
- SQL Server (System.Data.SqlClient)
- Swagger / OpenAPI

## Features

- GraphQL queries: `employees`, `employee(id)`, `departments`, `department(id)`
- REST API fallback at `/api/test/deps` and `/api/test/emp`
- Dapper data access with multi-result-set support
- Apollo tracing for GraphQL performance analysis

## How to Run

```bash
dotnet run --project GraphQLExample
```

The GraphQL endpoint is available at `http://localhost:5000/graphql`. Update the connection string in `appsettings.json` under `ConnectionStrings:DapperConn` to point to your SQL Server database.
