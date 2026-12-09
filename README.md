# .NET AOT Todos

An ultra-efficient, low-latency, and minimal-overhead full-stack web application demonstrating **Native Ahead-of-Time (AOT)** compilation in .NET 11. Designed to maximize throughput and developer clarity while minimizing resource consumption and operational friction.

---

## Architectural Highlights

### 1. Native AOT & Minimal Runtime Overhead
- **Framework**: .NET 11 (`net11.0`) compiled with `<PublishAot>true</PublishAot>` and `<InvariantGlobalization>true</InvariantGlobalization>`.
- **Slim Builder**: Utilizes `WebApplication.CreateSlimBuilder(args)` to eliminate unused subsystems, significantly reducing binary size and startup latency.
- **Efficiency**: Optimized for rapid scaling, minimal memory footprint, and low-cost containerized deployments.

### 2. Compile-Time Source Generation (`generators/`)
- **Custom Roslyn Generator (`AuthEntityGenerator`)**: Replaces heavy runtime reflection with compile-time generation of `IEntity<T>` implementations.
- **Zero-Reflection ORM Mapping**: Automatically generates SQL column lists, data reader mappings (`Read`), and parameter bindings (`Bind`), guaranteeing AOT compatibility and eliminating runtime inspection overhead.

### 3. Isolated Multi-Database Persistence (`storage/` & Dapper)
- **Dual SQLite Databases**:
  - `storage/todos.sqlite3`: Dedicated data store for domain task items.
  - `storage/auth.sqlite3`: Isolated data store for authentication credentials and session tokens.
- **Direct Data Access**: Leverages Dapper and raw ADO.NET SQLite connections through Unit of Work patterns (`IUnitOfWork`, `IAuthUnitOfWork`) to avoid heavy ORM abstraction layers.

### 4. High-Throughput View Rendering (RazorSlices)
- **Precompiled Slices (`app/Slices/`)**: Employs `RazorSlices` rather than full ASP.NET Core MVC Razor.
- **Allocation Efficiency**: Views (`Home.cshtml`, `Layout.cshtml`, `Todos/Index.cshtml`, `Auth/*.cshtml`) are precompiled directly to C# code, yielding zero runtime view compilation and sub-millisecond render times.

### 5. Feature-Slice Architecture (`app/Features/`)
- **Vertical Organization**:
  - `app/Features/Auth`: Domain entities, repositories, cookie authentication with session validation, and OTP flow routes.
  - `app/Features/Todos`: Todo entities, repositories, and index route handlers.
- **Maintainability**: Enhances maintainability by co-locating endpoints, data access logic, and domain models within feature boundaries.

---

## Project Structure

```text
.
├── Makefile               # Database provisioning and maintenance automation
├── README.md              # Project architecture and operational documentation
├── Todos.slnx             # Solution definition file
├── app/                   # Core web application
│   ├── Features/          # Vertical feature slices (Auth, Todos)
│   ├── Slices/            # RazorSlice view templates
│   ├── ViewModels/        # View models for rendered slices
│   ├── Program.cs         # Application entry point and slim pipeline configuration
│   └── Todos.csproj       # Project file with AOT configuration
├── generators/            # Roslyn Incremental Source Generators for AOT mapping
├── migrations/            # Versioned SQL migrations managed via Goose
│   ├── auth/              # Schema definitions for authentication & sessions
│   └── todos/             # Schema definitions for todos domain
└── storage/               # SQLite database instances (.sqlite3 files)
```

---

## Database Management & Tooling

Database migrations are managed deterministically using `goose` and coordinated via `make`:

```bash
# View available commands
make help

# Reset and recreate databases
make db-reset

# Run migrations individually
make db-auth-up
make db-todos-up

# Roll back migrations
make db-auth-down
make db-todos-down
```

---

## Running the Application

To run the application locally:

```bash
# Ensure databases are initialized
make db-reset

# Run the web application
dotnet run --project app/Todos.csproj
```
