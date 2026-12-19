# Project index and improvement review

Reviewed 19 December 2026. This index covers the running application and its supporting files. The `legacy` folder is archived history; it is outside the active solution. Findings come from a source and documentation review plus the two current automated tests. Concurrency, browser behavior, and production security have not been tested by this review.

## Where things are

| Location | Purpose |
| --- | --- |
| [Parent README](../../../README.md), [START HRMS.bat](../../../START%20HRMS.bat) | GitHub landing page and terminal launcher. |
| [Start-HRMS.ps1](../../Start-HRMS.ps1), [Directory.Build.props](../../Directory.Build.props), [AGENTS.md](../../AGENTS.md) | Startup, common .NET settings, and development conventions. |
| [HRMS.sln](../../src/HRMS.sln) | Active .NET solution. |
| [HRMS.Web](../../src/HRMS.Web/) | MVC startup, authentication, routes, pages, styles, and browser scripts. [Program.cs](../../src/HRMS.Web/Program.cs) configures the app; [ClientPortalController.cs](../../src/HRMS.Web/ClientPortalController.cs) handles setup and sign-in; [ClientOperationsController.cs](../../src/HRMS.Web/ClientOperationsController.cs) handles the operational forms. |
| [HRMS.Application](../../src/HRMS.Application/) | Role and permission catalog. |
| [HRMS.Infrastructure/ClientSchema](../../src/HRMS.Infrastructure/ClientSchema/) | The ERD-backed `ClientSchemaDb`, MariaDB migration, schema SQL, and first-run setup. |
| [HRMS.Domain](../../src/HRMS.Domain/) | An empty domain project at present. |
| [HRMS.Tests](../../src/HRMS.Tests/) | Two current database and web bootstrap tests. |
| [db](../../db/) | SQL installation export and setup explanation. The application itself applies the EF Core migration. |
| [docs](../README.md) | Installation, user guide, progress log, client ERD image, weekly notes, and technical references. |
| `legacy/` (local only) | Retired prototype and replaced files; excluded from Git and not part of the running app. |
| `.local` | Machine-specific data protection keys and startup files; excluded from source control. |

## Runtime and database

The parent batch file calls the PowerShell launcher in the current terminal. It prepares `db_hrms`, then starts the MVC site. The site registers one `ClientSchemaDb` and accepts `db_hrms` for normal runs; isolated `hrms_test_` databases are allowed for tests. The [MariaDB migration](../../src/HRMS.Infrastructure/ClientSchema/ClientSchemaMigration.cs) and [SQL export](../../db/install.sql) represent the client's 58-table ERD, translated to MariaDB. See the [data dictionary](DataDictionary.md) for tables and columns, [route list](APIReference.md) for endpoints, and [permission matrix](PermissionMatrix.md) for roles.

Working pages cover first-account setup, sign-in, rooms and housekeeping, guests and reservations, restaurant orders, a read-only kitchen ticket view, folios and recorded payments, stock movements, staff roles, and property settings. The ERD also contains purchasing and receiving, recipes, spa, parking, promotions and pricing, support tickets, communications, generated documents, refunds, and night audits; these do not yet have complete web workflows. The dashboard currently shows simple totals, and the room page is a list rather than a calendar-style room rack.

## Improvements, in recommended order

| Priority | Finding and evidence | Recommended work |
| --- | --- | --- |
| 1 — financial integrity | [Payment](../../src/HRMS.Web/ClientOperationsController.cs) reads a folio balance and adds a payment inside a transaction, but does not lock the folio or require a unique request reference. Closing a POS order similarly reads an open order and posts folio lines without an order lock or a unique source posting key. **Inferred risk:** simultaneous or retried requests could overpay or duplicate charges. | Add row locking or equivalent concurrency control, durable unique posting references, linked reversals, and concurrent integration tests for payment and POS close. Define how refunds and corrections work. |
| 2 — schema reliability | [Program.cs](../../src/HRMS.Web/Program.cs) suppresses EF Core's pending model changes warning. Current tests count tables and foreign keys but do not compare the model snapshot, migration, and SQL export column by column. | Regenerate a consistent model snapshot, remove the suppression, and add a migration drift check in CI. Keep the single `db_hrms` schema and SQL export aligned. See [EF Core migration guidance](https://learn.microsoft.com/ef/core/managing-schemas/migrations/managing). |
| 3 — account security | [Login](../../src/HRMS.Web/ClientPortalController.cs) uses password hashing and cookies, but there is no failed-attempt lockout, sign-in rate limit, or password change/reset flow. A username can also match a different employee's email, making the login query ambiguous. | Add lockout and rate limiting, account recovery/change, and one unambiguous login identifier policy. Test both collision and failed-attempt cases. See [ASP.NET Core Identity options](https://learn.microsoft.com/aspnet/core/security/authentication/identity-configuration) and [rate limiting](https://learn.microsoft.com/aspnet/core/performance/rate-limit). |
| 4 — traceability | The [schema](../../src/HRMS.Infrastructure/ClientSchema/ClientSchemaDb.cs) defines `audit_logs`, but active web actions do not write to it. Payment, stock, staff, and room status changes therefore lack a dedicated action trail. | Record actor, time, entity, and before/after state in the same transaction as each important change. Build correction workflows that preserve the original record. |
| 5 — workflow coverage | Only two [current tests](../../src/HRMS.Tests/) cover migration/bootstrap and basic routes. The listed operational forms and access rules lack automated regression coverage. | Add MariaDB integration tests for reservation overlap, check-in/out, POS, payment, stock, denied roles, retries, and concurrency. Add a small browser smoke test for startup and primary tasks. |
| 6 — staff experience | The [operations view](../../src/HRMS.Web/Views/ClientOperations/Index.cshtml) displays some forms even when the user's role cannot submit them; server authorization then denies the action. The reservation guest picker is capped at 300 names by the [controller](../../src/HRMS.Web/ClientOperationsController.cs). | Match visible controls to `Model.Grants`; add guest search and pagination. Give kitchen staff preparation/ready actions and build the room timeline requested for operations. |
| 7 — dates and states | Some screens use server-local `ToLocalTime()`, and housekeeping scheduling uses `DateTime.Today`, while the property has its own timezone. Room status changes can also be made without a clear occupancy transition rule. | Use the property's timezone for displayed times and business dates; define and enforce room and reservation state transitions. |
| 8 — maintainability | [ClientOperationsController.cs](../../src/HRMS.Web/ClientOperationsController.cs), the [single operations view](../../src/HRMS.Web/Views/ClientOperations/Index.cshtml), and [ClientSchemaDb.cs](../../src/HRMS.Infrastructure/ClientSchema/ClientSchemaDb.cs) contain several unrelated domains each. The domain project is empty; some loaded JavaScript still targets retired routes. | Split workflows and views by module, move transactional rules to services, place entities and mappings in focused files, and remove confirmed unused browser assets. Keep one shared database context and migration history. |

## Suggested development sequence

1. Stabilize the schema snapshot and add database drift checks before extending the ERD implementation.
2. Make payment, POS posting, and stock corrections safe under retries and concurrent use; add the matching integration tests and audit entries.
3. Harden staff sign-in and clarify permissions in the screens.
4. Build the remaining ERD workflows with the client, starting with kitchen status, purchasing/receiving, refunds, and night audit. Confirm tax, receipts, and payment policy before live financial use.
5. Improve the room rack, guest search, timezone handling, and code structure; run browser and accessibility checks.

## Verification and limits

On this review, `dotnet test src/HRMS.Tests/HRMS.Tests.csproj --no-restore --nologo --tl:off -v:q` passed **2 of 2 tests** against an isolated local MariaDB test database. No application code or schema was changed. This is a code review, not proof that every workflow, concurrent request, or production deployment is correct.
