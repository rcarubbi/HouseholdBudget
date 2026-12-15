# Household Budget

A local-first desktop app for tracking household income, expenses, and monthly
budgets. Built with .NET 10, Avalonia, and SQLite. The application UI is in
Brazilian Portuguese; this repository's documentation and source code are in
English.

## Features

- Browse monthly income, expenses, balances, and budget usage.
- Add one-off, monthly recurring, or limited installment entries.
- Edit or delete an entry across its entire series.
- Store data locally; no database server or network connection is required.
- Display currency, numbers, and dates using `en-GB` formatting.

## Requirements

- .NET 10 SDK
- Windows, macOS, or Linux desktop environment supported by Avalonia

## Run

```sh
dotnet run --project src/HouseholdBudget.Desktop/HouseholdBudget.Desktop.csproj
```

The database is stored at `%LOCALAPPDATA%\HouseholdBudget\budget.db` on
Windows, in the platform's local application-data directory on other systems.

## Build and test

Build the full solution:

```sh
dotnet build HouseholdBudget.slnx
```

Run the tests by layer:

```sh
dotnet test tests/HouseholdBudget.Domain.Tests/HouseholdBudget.Domain.Tests.csproj
dotnet test tests/HouseholdBudget.Application.Tests/HouseholdBudget.Application.Tests.csproj
dotnet test tests/HouseholdBudget.Infrastructure.Tests/HouseholdBudget.Infrastructure.Tests.csproj
dotnet test tests/HouseholdBudget.Architecture.Tests/HouseholdBudget.Architecture.Tests.csproj
```

Domain and application tests are unit tests. Infrastructure tests use temporary
SQLite database files, so Docker and Testcontainers are not required.

## Project layout

```text
src/
  HouseholdBudget.Domain/          Domain rules
  HouseholdBudget.Application/     Use cases and application contracts
  HouseholdBudget.Infrastructure/  SQLite persistence
  HouseholdBudget.Desktop/         Avalonia desktop UI
tests/
  HouseholdBudget.Domain.Tests/
  HouseholdBudget.Application.Tests/
  HouseholdBudget.Infrastructure.Tests/
  HouseholdBudget.Architecture.Tests/
```

NuGet package versions are centrally managed in `Directory.Packages.props`.
