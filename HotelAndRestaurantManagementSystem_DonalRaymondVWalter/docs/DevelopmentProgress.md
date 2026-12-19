# Development progress

## Project review — 19 December 2026

Indexed the active solution and documented its startup path, database, source modules, tests, and improvement priorities in the [project index](technical/ProjectIndex.md). The review identified payment and POS concurrency risks, a suppressed EF Core model drift warning, sign-in hardening needs, missing audit writes, thin workflow test coverage, and unfinished ERD modules. These are review findings, not completed fixes. The two current automated tests passed against an isolated MariaDB test database. No application code or database schema changed during this review.

Updated 19 December 2026. The [Week 51 report](weekly/2026-W51/README.md) gives the readable summary and daily notes.

## Current change

The active web app uses the client's ERD through one MariaDB database, `db_hrms`. The migration installs 58 client tables and 116 foreign keys. The running site exposes the client portal, room and guest workflows, reservations, restaurant orders, folios, payments, inventory, and staff roles. The old implementation is archived outside the active projects.

The launcher now starts in the current VS Code terminal. It prepares the database, tries the standard local XAMPP login when available, prints the website address, and stops with Ctrl+C. The first administrator is created on the website.

## Verification performed

The solution built without warnings. Two current automated tests passed against temporary MariaDB databases. A local HTTP walkthrough verified booking, checkout, room-charge posting, restaurant ordering, payment, stock, and role access. The launcher served the first-account page with HTTP 200 from the actual `db_hrms` database and stopped cleanly in the same terminal.

## Limits and next work

The ERD's purchasing, recipes, spa, parking, promotions, support tickets, communications, refunds, documents, and night audit domains still need full screens and business rules. Card payments are recorded after processing outside the app. Tax and receipt rules need client review before production financial use. Next work is to complete and test those workflows against the ERD database.

## Documentation update

The parent [GitHub README](../../README.md) now explains the local start, working features, database, limits, and where to find help. The [weekly folder](weekly/2026-W51/README.md) has a summary and one page for each day of 14–20 December. Only 16 and 19 December have confirmed work; the other pages do not invent progress. Current technical references are grouped in `docs/technical`, and replaced notes are preserved under `legacy/docs`.

This documentation pass did not change application code or the database schema. All current Markdown file links were checked after the moves. No additional .NET tests were run for these documentation-only changes. The remaining task is to add verified daily entries as new work happens and finish the incomplete ERD workflows described above.

## Root file cleanup

The active app keeps `.gitignore` to exclude local credentials and build output, `Directory.Build.props` for the .NET target framework, `Start-HRMS.ps1` for the launcher, `.editorconfig` for editor formatting, and `AGENTS.md` for development guidance. The old `package.json` and its browser check targeted retired routes, so they and their screenshots were archived under `legacy`. The duplicate application-folder README was archived; the parent [GitHub README](../../README.md) is now the single project landing page. No runtime code or database schema changed, and no .NET tests were needed for these file moves.
