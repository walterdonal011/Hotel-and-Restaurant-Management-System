# Current architecture

The ASP.NET Core MVC application runs on Kestrel and connects to one XAMPP MariaDB database, `db_hrms`. Its only registered data context is `ClientSchemaDb`. The EF Core migration in `src/HRMS.Infrastructure/ClientSchema` installs the MariaDB translation of the client's 58-table ERD, and `db/install.sql` contains the matching SQL.

The website exposes the client portal and its operational routes. The previous application's source is archived under `legacy/source` and is outside the active projects. The current test suite uses the ERD-backed application.

Staff credentials live in the ERD's `staff_users` table as salted password hashes. `roles`, `permissions`, `role_permissions`, and `staff_roles` control the operations available to each account. The first administrator is created from a loopback-only setup webpage. Mutating forms require anti-forgery tokens.

Reservations use `reservations`, `reservation_rooms`, and `reservation_guests`; checkout posts a room charge to `folios` and `folio_line_items`. Restaurant orders use `pos_orders` and `pos_order_items`; closing an order posts its lines to a folio. Payments use the ERD's `payments` table, while inventory changes are recorded in `stock_movements`.

The database defines further ERD domains whose complete workflows are still being built. Their status is in the [current weekly report](../weekly/2026-W51/README.md).
