# Week 51 progress: 14–20 December 2026

*Written on Saturday, 19 December. Sunday has not happened yet.*

This week began with an earlier hotel and restaurant prototype. After reviewing the client's ERD, we rebuilt the active application around that design. The running website now connects to one XAMPP MariaDB database, `db_hrms`. Its migration creates the ERD's 58 tables and 116 foreign keys, using MariaDB-compatible types. The previous implementation is kept in `legacy/source` for reference and is outside the running projects.

The main web flows are connected to the ERD tables: room setup and housekeeping, guests and reservations, check-in and checkout, restaurant orders and kitchen tickets, folios and payments, inventory movements, and employee roles. Checkout posts the room charge to the guest folio. The first administrator is created on the website; no administrator credentials are placed in the launcher.

Starting the app is simpler now. `START HRMS.bat` runs in the VS Code terminal where it was launched, prepares `db_hrms`, and prints the local website address. It no longer opens a second PowerShell window. On the standard local XAMPP setup, it can detect the blank-password MariaDB account automatically.

## What we checked

The current solution builds without warnings. Two automated tests pass against temporary MariaDB databases. They check the ERD structure, first-account setup, the single active database context, and removal of old web routes. A local browser-style HTTP walkthrough also covered booking, checkout, room charging, a restaurant order, payment, stock, and role-based access. The actual `db_hrms` database has the ERD schema and no staff account yet, so the owner can create the first account in the browser.

## Still to build

The ERD contains tables for purchasing, recipes, spa, parking, promotions, support tickets, communications, refunds, documents, and night audit. Their complete screens and business rules are still pending. Card payments currently record transactions handled outside the app. Tax and receipt rules need client review before live financial use.

## Daily record

- [Monday, 14 December](daily/2026-12-14.md)
- [Tuesday, 15 December](daily/2026-12-15.md)
- [Wednesday, 16 December](daily/2026-12-16.md)
- [Thursday, 17 December](daily/2026-12-17.md)
- [Friday, 18 December](daily/2026-12-18.md)
- [Saturday, 19 December](daily/2026-12-19.md)
- [Sunday, 20 December](daily/2026-12-20.md)

Only 16 and 19 December have work that can be confirmed from the project records. The other entries say so directly rather than assigning work to a date without evidence.
