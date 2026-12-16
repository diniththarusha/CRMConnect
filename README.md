# CRMConnect

![ASP.NET Core](https://img.shields.io/badge/Backend-ASP.NET%20Core-512BD4?style=flat-square&logo=dotnet&logoColor=white) ![Oracle](https://img.shields.io/badge/Database-Oracle-F80000?style=flat-square&logo=oracle&logoColor=white) ![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?style=flat-square&logo=dotnet&logoColor=white)

A customer relationship management application built with ASP.NET Core MVC and Oracle Database. It includes customer profiles, sales activity tracking, task management, communication history, and an administrator area.


ASP.NET Core MVC + Oracle Database CRM. **All 5 modules complete**: Customer Profiles, Sales Tracking, Task Management, Communication Log, and Admin Panel.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Oracle Database (Oracle XE 21c is free: https://www.oracle.com/database/technologies/xe-downloads.html)
- Visual Studio 2022 (Community is fine) or VS Code with the C# Dev Kit extension

## Setup

### 1. Create the Oracle schema
Connect to your Oracle instance as your app user, then run:
```sql
@Database/schema.sql
@Database/seed_data.sql
```
This creates all 5 tables (`users`, `customers`, `sales_activities`, `tasks`, `communication_log`) and seeds 2 users + 3 customers.

**Seed login:**
- Email: `tharusha@crmconnect.lk` (role: SalesRep) or `admin@crmconnect.lk` (role: Admin)
- Password: `Password123`

### 2. Set your connection string
Edit `appsettings.json`:
```json
"OracleDb": "User Id=YOUR_DB_USER;Password=YOUR_DB_PASSWORD;Data Source=localhost:1521/XEPDB1;"
```

### 3. Restore & run
```bash
cd CRMConnect
dotnet restore
dotnet run
```
Open the URL shown in the terminal. In Visual Studio: open the folder, let it restore, press F5.

## What's Working

- **Login/Logout** — session-based auth, SHA-256 password hashing (`Services/AuthService.cs`)
- **Dashboard** — live customer/task/deal stats, upcoming tasks, recent sales activity
- **Customer Profiles** — full CRUD, search, detail view with linked Sales Activities and Communication Log
- **Sales Tracking** — pipeline list filterable by stage (Lead/Negotiation/Closed), add/edit/delete, linked to customers
- **Task Management** — list filterable by status, one-click status cycling (Pending → In Progress → Done), add/edit/delete
- **Communication Log** — append-only log of calls/emails/meetings per customer, addable from the Customer Details page
- **Admin Panel** — Admin-only user management (add/edit/delete users, reset passwords), gated by role check

## Project Structure

```
CRMConnect/
├── Program.cs, appsettings.json, CRMConnect.csproj
├── Models/         # Customer, User, SalesActivity, TaskItem, CommunicationLog
├── Data/           # Repositories — raw ADO.NET against Oracle, + DbValue null-safety helper
├── Services/       # Business logic / validation layer
├── Controllers/    # BaseController (auth guard), one controller per module
├── Views/          # Razor views per controller + shared layout
├── wwwroot/        # css/site.css, js/site.js
└── Database/       # schema.sql, seed_data.sql
```

## Design Notes

- **Service layer returns tuples** (`(bool Success, string? Error)`) instead of throwing — keeps expected validation failures cheap to handle without try/catch.
- **`DbValue.Of()` helper** wraps nullable fields before binding to Oracle parameters — ODP.NET needs explicit `DBNull.Value`, not a plain C# `null`, or the parameter type can't be inferred.
- **Admin Panel access control** — `AdminController` overrides `OnActionExecuting` to layer a role check on top of `BaseController`'s login check; non-admins get a 403.
- **Communication Log is append-only** (no edit), matching the case study's "record communication" framing — only Create/Read/Delete.

## Known Limitations / Possible Extensions

- Passwords are SHA-256 hashed without a salt — fine for this assignment, but use BCrypt/PBKDF2 for anything real
- No pagination on list pages — fine at seed-data scale, would need it for production volumes
- Sales rep assignment is a flat dropdown of all `SalesRep` users — no territory/workload logic
- Could add: CRM-Mobile integration (shared Oracle backend instead of in-memory mock data), email notifications for task due dates, CSV export on list pages
