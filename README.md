# Hotel & Restaurant Management System

This is a local web app for managing a hotel and its restaurant. Staff can set up rooms, take reservations, check guests in and out, handle restaurant orders, record payments, track stock, and manage employee access. The project is still being developed; the sections below show what works now and what remains.

## Start the app

You need the **.NET 10 SDK** and **XAMPP with MariaDB**. The local setup has been checked with MariaDB 10.4.32. Start MySQL in XAMPP if it is not already running. Apache is only needed if you want to use phpMyAdmin.

Open this folder in VS Code, choose **Terminal → New Terminal**, and run:

```powershell
.\START HRMS.bat
```

The app builds and starts in that same terminal; it does not open another PowerShell window. The launcher prepares a single MariaDB database named `db_hrms`. It will use the standard local XAMPP account when available or ask for the database login if needed. Create the **first administrator on the website**, not in the terminal.

Open the address printed by the launcher. On a machine without a trusted local HTTPS certificate, it is usually [http://127.0.0.1:5101](http://127.0.0.1:5101). Keep the terminal running while you use the app, and press **Ctrl+C** there to stop it.

## What works today

- Rooms, room types, rates, housekeeping status, and cleaning tasks.
- Guests, reservations, overlap checks, check-in, checkout, and room charges on folios.
- Dining areas, tables, menu items, restaurant orders, and a kitchen ticket view.
- Folio balances and recorded cash, card, or bank payments.
- Inventory items and stock movements.
- Employee accounts, roles, and property settings.

The database follows the [client's ERD](HotelAndRestaurantManagementSystem_DonalRaymondVWalter/docs/Client-ERD.png): 58 client tables and 116 foreign keys, translated for MariaDB. The web app connects to **`db_hrms` only**. Some ERD areas, including purchasing, spa, parking, support tickets, and night audit, still need full screens and workflows. Card payments are recorded after processing outside the app. See the [weekly progress report](HotelAndRestaurantManagementSystem_DonalRaymondVWalter/docs/weekly/2026-W51/README.md) for the current status and verification.

## Project files

- [Application source](HotelAndRestaurantManagementSystem_DonalRaymondVWalter/src) — ASP.NET Core MVC, EF Core, and MariaDB integration.
- [Database setup notes](HotelAndRestaurantManagementSystem_DonalRaymondVWalter/db/README.md) — the ERD migration and SQL installation export.
- [Documentation index](HotelAndRestaurantManagementSystem_DonalRaymondVWalter/docs/README.md) — installation, staff guide, technical notes, and weekly reports.
- The earlier prototype is stored locally in `legacy/`. Git excludes it from this repository.

## For developers

The active solution is [HRMS.sln](HotelAndRestaurantManagementSystem_DonalRaymondVWalter/src/HRMS.sln). The launcher handles the normal first run. For a manual start, set `ConnectionStrings__Hotel` to a MariaDB connection string for `db_hrms`, run `dotnet run --project src/HRMS.Web -- --prepare`, then run `dotnet run --project src/HRMS.Web` from the application folder. Keep passwords and local backups out of source control.

The current test suite uses temporary MariaDB databases. Test instructions are in [Testing.md](HotelAndRestaurantManagementSystem_DonalRaymondVWalter/docs/technical/Testing.md). The full ERD is installed, while several workflows still need implementation and client review before live financial use.
