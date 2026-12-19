# Cafe Management Web

A Turkish-language café management application built with **ASP.NET Core MVC and .NET 6**. It brings ingredient inventory, recipe costing, sales volume and account management into a single web interface.

![.NET](https://img.shields.io/badge/.NET-6.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4)
![SQL Server](https://img.shields.io/badge/SQL_Server-ADO.NET-CC2927?logo=microsoftsqlserver&logoColor=white)
[![Build](https://github.com/alikorogluts/cafe-management-web/actions/workflows/build.yml/badge.svg)](https://github.com/alikorogluts/cafe-management-web/actions/workflows/build.yml)

The Windows Forms counterpart is available in [Cafe Management Desktop](https://github.com/alikorogluts/cafe-management-desktop).

## Overview

The original AMC project was designed to help café operators organize ingredients, define recipes and calculate menu costs using a centralized database.

| Module | Responsibilities |
| --- | --- |
| Dashboard | Sales overview, menu data and reporting interface |
| Ingredients | List, add and remove products with quantities and costs |
| Kitchen recipes | Manage ingredients and quantities for kitchen menus |
| Bar recipes | Define beverage recipes and calculate menu costs |
| Prepared recipes | Organize processed and reusable recipe components |
| Accounts | Registration, email verification and session-based login |

## Interface screenshots

Actual browser captures of the original Razor login and registration views, rendered from the recovered project's local .NET 10 compatibility test copy. The published application source still targets .NET 6; no database-backed workflows were exercised for these images.

| Sign in | Registration |
| --- | --- |
| [![Cafe Management sign in](docs/screenshots/login.jpg)](docs/screenshots/login.jpg) | [![Cafe Management registration](docs/screenshots/register.jpg)](docs/screenshots/register.jpg) |

## Technology

- **Backend:** C#, ASP.NET Core MVC, .NET 6
- **Database:** Microsoft SQL Server, ADO.NET with Microsoft.Data.SqlClient, SQL queries and stored procedures
- **Frontend:** Razor, Bootstrap, JavaScript, jQuery and Chart.js
- **Email:** SMTP-based account verification
- **Build:** GitHub Actions

## Project structure

```text
AMC.sln
AMC/
  Controllers/     MVC actions and request handling
  Models/          Application and view models
  Services/        Database access and business operations
  Views/           Razor pages and shared layouts
  wwwroot/         Styles, scripts, fonts and images
  Program.cs       Application startup and dependency injection
  appsettings.json
docs/
  screenshots/     Illustrated interface previews
```

## Local development

### Prerequisites

- .NET 6 SDK
- Microsoft SQL Server with the application's original tables and stored procedures
- A test SMTP account if account verification is needed

The original SQL schema, seed data and database backup were not available in the recovered source archive. A compatible database must be supplied for database-dependent features.

### Configuration

Set the connection string and email settings in your local environment. Do not commit real credentials.

| Environment variable | Purpose |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | SQL Server connection string |
| `Email__SmtpServer` | SMTP hostname |
| `Email__SmtpPort` | SMTP port |
| `Email__SenderName` | Sender display name |
| `Email__SenderEmail` | Test mailbox address |
| `Email__SmtpPassword` | SMTP credential |

### Restore, build and run

```bash
dotnet restore AMC.sln
dotnet build AMC.sln
dotnet run --project AMC/AMC.csproj
```

Open the URL printed in the terminal. The original launch profile uses `https://localhost:7158` and `http://localhost:5256`.

## Project status

This repository preserves the historical .NET 6 project and its original business logic. Real SQL Server and SMTP credentials have been removed from source control; email configuration now comes from application configuration.

.NET 6 is out of support. Legacy account handling (including plaintext password storage), authorization, request validation, dependency upgrades and a reproducible database schema require further work before production use. Some dashboard figures are placeholders. Build automation is included; end-to-end functionality has not been verified against the original database.

Use an isolated development database and synthetic data only. This is a portfolio archive, not a production deployment.

---

Developed by **Ali Köroğlu**.
