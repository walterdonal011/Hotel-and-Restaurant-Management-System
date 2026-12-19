# MariaDB database

The Windows launcher creates and updates one application database, `db_hrms`, in XAMPP MariaDB. No SQL import is needed. On first use, the website asks for the administrator account.

`install.sql` is the MariaDB translation of the client's 58-table ERD. UUID fields use `CHAR(36)`, timestamp fields use `DATETIME(6)` in UTC, and JSON fields use MariaDB's JSON alias. The same SQL is embedded in the EF Core migration at `src/HRMS.Infrastructure/ClientSchema`. The migration creates 116 foreign keys and tracks its version in `__EFMigrationsHistory`.

The previous application schema was replaced after local SQL backups were saved in the ignored `.local` folder. The web app has one database connection and uses only the ERD-backed context. Do not import `install.sql` over an existing database with tables. For a manual installation, create an empty `db_hrms` database, select it, then import `install.sql` once and run the application to seed property settings and roles.
