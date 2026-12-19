# Access roles

The first account receives the Super Administrator role. The application seeds 23 role templates from `AccessCatalog` into the ERD's `roles`, `permissions`, and `role_permissions` tables. Administrators can create employee accounts and select a role on the Staff page.

Operations check permission grants on the server. Examples: `reserve` creates bookings, `desk` changes arrival and departure status, `clean` updates housekeeping, `pos` opens and edits restaurant orders, `cashier` closes orders and takes payments, `inventory` changes stock, and `admin` manages accounts and property settings. Disabled accounts cannot use protected workspaces. The final active Super Administrator cannot be disabled.

Role names and their grants are defined in `src/HRMS.Application/AccessCatalog.cs`. The ERD schema stores the assigned roles and grants for the running application.
