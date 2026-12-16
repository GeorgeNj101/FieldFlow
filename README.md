# FieldFlow

[![CI](https://github.com/GeorgeNj101/FieldFlow/actions/workflows/ci.yml/badge.svg)](https://github.com/GeorgeNj101/FieldFlow/actions/workflows/ci.yml)

A work-order management API for mechanical service businesses, built with ASP.NET Core and Entity Framework Core.

FieldFlow manages work orders, equipment, and technicians while providing a structured CSV import pipeline for handling inconsistent data from legacy ERP systems. It validates incoming records, imports valid work orders, and reports every rejected row with specific reasons.

**Tech Stack:** C#, ASP.NET Core (.NET 10), Entity Framework Core, SQL Server, xUnit, Docker, GitHub Actions.

## Core Functionality

- **Work Order Management:** Create, retrieve, update, and delete work orders through RESTful API endpoints.
- **Equipment Management:** Associate work orders with equipment and maintain equipment records.
- **Technician Assignment:** Assign technicians to work orders while supporting unassigned jobs.
- **CSV Import:** Process legacy ERP exports with inconsistent formatting, invalid values, and missing references.
- **Validation Reporting:** Identify multiple errors within a single row and return actionable feedback.
- **Automated Testing:** Use xUnit to verify application behavior and GitHub Actions to run tests on every push.

## CSV Import Pipeline

One of the central features of FieldFlow is its CSV import pipeline. Legacy ERP exports often contain inconsistent dates, unexpected enum values, whitespace, missing references, and malformed records.

Rather than rejecting an entire file when one record fails, FieldFlow processes each row independently and separates valid records from rejected ones.

### Example input

The following rows demonstrate some of the data inconsistencies the importer handles. See [`sample-workorders-csv.csv`](sample-workorders-csv.csv).

```csv
Title,Description,Status,Priority,Equipment,Technician,DueDate
  Annual inspection ,Preventative maintenance,SCHEDULED,medium,Boiler-2, James Carter ,12/22/2026
Fix thermostat,Lobby too warm,IP,low,TSTAT-9,Maria Lopez,20-Dec-2026
Leak repair,"Pipe burst, flooding unit B",new ,urgent,PUMP-4,Unknown Tech,2026-12-18
Duct cleaning,Airflow low,Scheduled,Medium,AHU-3,James Carter,2026-13-40
```

The importer normalizes and validates the records before deciding which ones can be saved.

For example:
- Leading and trailing whitespace is removed.
- Supported status aliases are mapped to their corresponding enum values.
- Multiple date formats are supported.
- Equipment and technician names are resolved against database records.
- Invalid records are skipped with all detected validation errors.

### Example import response

```json
{
  "importedCount": 7,
  "skippedCount": 5,
  "skipped": [
    {
      "rowNumber": 5,
      "reasons": ["Title is missing"]
    },
    {
      "rowNumber": 6,
      "reasons": [
        "Unknown priority 'urgent'",
        "Unknown equipment 'PUMP-4'",
        "Unknown technician 'Unknown Tech'"
      ]
    },
    {
      "rowNumber": 8,
      "reasons": ["Row is blank"]
    },
    {
      "rowNumber": 9,
      "reasons": ["Invalid due date '2026-13-40'"]
    },
    {
      "rowNumber": 10,
      "reasons": ["Unknown status 'unknown'"]
    }
  ]
}
```

![CSV import result in the terminal](docs/import.png)

### How the pipeline works

The import process follows three distinct stages:

**1. Extract — CSV Reading**

[`WorkOrderCsvReader`](src/FieldFlow.Api/Import/WorkOrderCsvReader.cs) reads the uploaded CSV and converts each record into a structured row object.

The reader preserves raw text values so that individual parsing or validation failures do not prevent the rest of the file from being processed.

**2. Transform — Parsing and Validation**

[`WorkOrderTransformer`](src/FieldFlow.Api/Import/WorkOrderTransformer.cs) applies business rules to each parsed row.

It handles:
- Text normalization and required-field validation.
- Status and priority parsing, including supported aliases.
- Date parsing across supported formats.
- Equipment and technician lookup using case-insensitive dictionaries.
- Collection of multiple validation errors per row.

The result is a `TransformResult` containing valid `WorkOrder` objects and skipped rows with their associated error messages.

**3. Load — Database Persistence**

The import endpoint in [`WorkOrdersController`](src/FieldFlow.Api/Controllers/WorkOrdersController.cs) persists valid work orders to SQL Server within a database transaction.

This keeps CSV parsing and transformation logic separate from HTTP handling and database persistence.

## Architecture & Design Decisions

FieldFlow uses a layered approach to separate application responsibilities.

| Component | Responsibility |
|---|---|
| Controllers | Handle HTTP requests and responses |
| Models | Define application entities and enums |
| Data | Configure EF Core and database relationships |
| Import | Handle CSV extraction, parsing, transformation, and validation |

### Key engineering decisions

**Separate transformation from persistence**

The CSV transformation logic does not depend on HTTP requests or database access. This makes the business rules independently testable and easier to maintain.

**Validate every field**

The transformer collects all validation errors for a row instead of stopping at the first failure. This reduces the number of correction cycles required when importing legacy data.

**Explicit enum conversion**

Work-order status and priority are represented as C# enums and stored as readable strings in the database through EF Core value conversions.

**Protect historical records**

Deleting equipment associated with existing work orders is restricted to preserve service history. Technician assignments can be cleared without deleting the associated work orders.

**Use database transactions**

Valid records from an import are persisted together within a transaction, preventing partially committed imports if persistence fails.

## API Reference

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/workorders` | Retrieve all work orders |
| GET | `/api/workorders/{id}` | Retrieve a work order by ID |
| POST | `/api/workorders` | Create a work order |
| PUT | `/api/workorders/{id}` | Update a work order |
| DELETE | `/api/workorders/{id}` | Delete a work order |
| POST | `/api/workorders/import` | Import work orders from a CSV file |

Invalid input returns HTTP `400` with validation details. Requests for nonexistent resources return HTTP `404`.

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- Git

### 1. Clone the repository

```bash
git clone https://github.com/GeorgeNj101/FieldFlow.git
cd FieldFlow
```

### 2. Start SQL Server

Run SQL Server in a Docker container:

```bash
docker run -d --name fieldflow-sql --platform linux/amd64 --restart unless-stopped \
  -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD='Local_Dev_Pass1' \
  -p 1433:1433 -v fieldflow-data:/var/opt/mssql \
  mcr.microsoft.com/mssql/server:2022-latest
```

The password above is for local development only.

### 3. Configure the connection string

Store the database connection string using .NET User Secrets rather than committing credentials to source control.

```bash
dotnet user-secrets set "ConnectionStrings:FieldFlow" \
  "Server=localhost,1433;Database=FieldFlow;User Id=sa;Password=Local_Dev_Pass1;TrustServerCertificate=True" \
  --project src/FieldFlow.Api
```

### 4. Restore dependencies and initialize the database

Allow SQL Server approximately 30 seconds to initialize, then run:

```bash
dotnet restore
dotnet tool restore
dotnet ef database update --project src/FieldFlow.Api
```

### 5. Run the API

```bash
dotnet run --project src/FieldFlow.Api
```

### 6. Import the sample CSV

From a second terminal:

```bash
curl -F "file=@sample-workorders-csv.csv" http://localhost:5217/api/workorders/import
```

The API will return a summary of imported records and any skipped rows.

## Running Tests

Run the test suite from the repository root:

```bash
dotnet test
```

The xUnit tests validate application behavior, including CSV parsing, transformation rules, and input validation.

The test suite does not require a running SQL Server instance or Docker.

GitHub Actions automatically executes the tests on every push through the repository's CI workflow.

## Known Limitations

- Importing the same CSV file multiple times creates duplicate work orders. Preventing duplicate imports would require a unique external reference from the source ERP system.
- Ambiguous dates using slashes are interpreted as month-first. For example, `3/4/2026` is March 4, 2026.
- `createdAt` is stored in UTC, but GET responses do not currently include an explicit timezone marker.
- Authentication and authorization have not yet been implemented.

## Development Process & AI-Assisted Engineering

FieldFlow was developed through an iterative workflow using Claude Code as an AI-assisted development tool.

I took ownership of the core application development, including the data models, Entity Framework Core configuration, CRUD functionality, and the CSV extraction, parsing, and transformation logic.

AI tools were used to accelerate project scaffolding, generate supporting tests, review implementation decisions, and identify potential edge cases. I evaluated generated suggestions, corrected implementation issues, and used automated tests and manual verification to validate the application.

One example was the CSV transformation pipeline: an initial implementation passed the build but did not correctly handle the sample data. Testing exposed the issue, and I worked through the parsing and validation logic to correct it.

The development process emphasized understanding the underlying implementation, making deliberate engineering decisions, and validating behavior rather than relying solely on generated code.