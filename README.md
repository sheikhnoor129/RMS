# Property Rental Management System

## Overview

This repository contains a Windows Forms rental management application built in .NET with a clear separation between the UI and the core business/data layer.

- `RentalManagement.WindowsApp` is the WinForms desktop application.
- `RentalManagement.Core` contains models, service interfaces, services, mocks, and database helpers.
- `DatabaseSetup.sql` contains the SQL Server database schema, sample data, and tables used by the app.

## Tech Stack

- .NET 10.0 (`net10.0-windows`) for both projects
- Windows Forms (`WinForms`) desktop UI
- `System.Data.SqlClient` for database access
- `System.Configuration.ConfigurationManager` for App.config settings
- `LiveChartsCore.SkiaSharpView.WinForms` for charting in the UI

## Solution Structure

```
RentalManagement.sln
DatabaseSetup.sql
RentalManagement.Core/
  RentalManagement.Core.csproj
  Helpers/
    DbHelper.cs
  Interfaces/
    IAdminService.cs
    IPropertyService.cs
    IRentalAgreementService.cs
    ITenantService.cs
  Models/
    AdminUser.cs
    Property.cs
    RentalAgreement.cs
    Tenant.cs
  Services/
    PropertyService.cs
    RentalAgreementService.cs
    TenantService.cs
    ServiceFactory.cs
    Mocks/
      MockAdminService.cs
      MockPropertyService.cs
      MockRentalAgreementService.cs
      MockTenantService.cs
RentalManagement.WindowsApp/
  RentalManagement.WindowsApp.csproj
  Program.cs
  App.config
  MainForm.cs
  LoginForm.cs
  PropertyForm.cs
  TenantForm.cs
  RentalAgreementForm.cs
  DashboardControl.cs
  PropertiesControl.cs
  TenantsControl.cs
  AgreementsControl.cs
  ... Designer and resource files
```

## Project Details

### RentalManagement.Core

This project contains the backend logic and data models.

#### Key folders and files

- `Helpers/DbHelper.cs`
  - Reads `RentalDB` connection string from `App.config`
  - Creates `SqlConnection` instances

- `Interfaces/`
  - `IPropertyService`, `ITenantService`, `IRentalAgreementService`, `IAdminService`
  - Define CRUD operations and search methods used by the UI.

- `Models/`
  - `Property`, `Tenant`, `RentalAgreement`, `AdminUser`
  - Represent database entities and application data.

- `Services/`
  - `PropertyService.cs`, `TenantService.cs`, `RentalAgreementService.cs`
  - Implement actual SQL Server data access using ADO.NET and `System.Data.SqlClient`
  - Perform CRUD operations and search/filter queries

- `ServiceFactory.cs`
  - Reads `UseMockDatabase` from `App.config`
  - Provides either real database services or mock services for testing/demo

- `Mocks/`
  - Provide in-memory fake data sets and implementations
  - Used when `UseMockDatabase=true`

### RentalManagement.WindowsApp

This is the WinForms desktop UI project.

#### Key files

- `Program.cs`
  - Application entry point
  - Shows `LoginForm` before launching `MainForm`

- `App.config`
  - Stores `UseMockDatabase` setting and `RentalDB` connection string
  - Default connection string uses local SQL Server instance (`Data Source=.;Initial Catalog=RentalManagementDB;Integrated Security=True;`)

- `LoginForm.cs`
  - Admin login screen
  - Uses `IAdminService` to authenticate users
  - Allows only authorized admin access before showing main dashboard

- `MainForm.cs`
  - The main application shell
  - Loads dashboards and controls for properties, tenants, and agreements

- `PropertiesControl.cs`, `TenantsControl.cs`, `AgreementsControl.cs`, `DashboardControl.cs`
  - Page controls for managing property listings, tenants, rental agreements, and summary charts

- `PropertyForm.cs`, `TenantForm.cs`, `RentalAgreementForm.cs`
  - Modal forms for add/edit operations

## Database

### `DatabaseSetup.sql`

Defines SQL Server objects and sample data for the application.

- Creates database `RentalManagementDB`
- Tables:
  - `Properties`
  - `Tenants`
  - `RentalAgreements`
- Inserts sample properties, tenants, and rental agreements

### Connection and configuration

- `RentalManagement.WindowsApp/App.config` contains:
  - `UseMockDatabase` = `true` by default
  - `RentalDB` connection string

If you want the app to connect to the real SQL database, set:

```xml
<add key="UseMockDatabase" value="false" />
```

## Data Access and API Calls

This project does not expose an external web API. Instead, it uses internal service methods and ADO.NET calls.

### PropertyService API

- `List<Property> GetAll()`
- `Property GetById(string id)`
- `void Add(Property property)`
- `void Update(Property property)`
- `void Delete(string id)`
- `Task<List<Property>> GetAllAsync()`
- `List<Property> Search(string keyword, string statusFilter)`

### TenantService API

- `List<Tenant> GetAll()`
- `Tenant GetById(string id)`
- `void Add(Tenant tenant)`
- `void Update(Tenant tenant)`
- `void Delete(string id)`
- `Task<List<Tenant>> GetAllAsync()`
- `List<Tenant> Search(string keyword, string searchField)`

### RentalAgreementService API

- `List<RentalAgreement> GetAll()`
- `RentalAgreement GetById(string id)`
- `void Add(RentalAgreement agreement)`
- `void Update(RentalAgreement agreement)`
- `void Delete(string id)`
- `Task<List<RentalAgreement>> GetAllAsync()`
- `List<RentalAgreement> Search(string keyword, string statusFilter)`

### AdminService API

- `AdminUser Authenticate(string username, string password)`
- `List<AdminUser> GetAll()`

## How it works

- `ServiceFactory` chooses between real database services and mock services.
- Data access services use `SqlConnection`, `SqlCommand`, `SqlDataReader`, and transactions.
- The Windows Forms UI calls service methods to load, add, update, delete, and search entities.

## Running the project

1. Open `RentalManagement.sln` in Visual Studio.
2. If using the SQL Server database, ensure SQL Server is running and `RentalManagementDB` exists.
3. Run `DatabaseSetup.sql` in SQL Server Management Studio or another SQL tool to create database objects and seed sample data.
4. Set `RentalManagement.WindowsApp` as the startup project.
5. Build and run.

## Notes

- The UI currently authenticates administrators through `IAdminService`.
- Mock data is available for offline/demo usage via the `Mocks` folder.
- The project uses a local SQL Server connection string; adjust `App.config` for your environment.

---

If you want, I can also add a `CONTRIBUTING.md` or improve this README with usage screenshots and exact sample credentials.