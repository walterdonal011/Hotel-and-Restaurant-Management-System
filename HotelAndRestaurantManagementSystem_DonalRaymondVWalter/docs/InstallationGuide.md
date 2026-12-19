# Windows installation

1. Install the .NET 10 SDK and XAMPP with MariaDB. The tested local MariaDB version is 10.4.32.
2. In VS Code, choose **Terminal > New Terminal** and run `.\START HRMS.bat` from the parent project folder. The server stays in that terminal and does not open a separate PowerShell window. Enter the MariaDB username and password if prompted. XAMPP's local `root` account often has a blank password.
3. The launcher creates or updates **one** application database named `db_hrms`, then prints the website address. Open that address and create the first administrator account on the webpage. The password must be at least 12 characters.
4. Keep the VS Code terminal open while using the app. Press **Ctrl+C** to stop it, and run the same command next time. The launcher detects the standard local XAMPP account when available. If you enter a different login, it tries to save it for your Windows account in the ignored `.local` directory.

Apache is needed only for phpMyAdmin. If XAMPP is installed outside `C:\xampp`, start MariaDB from the XAMPP Control Panel first.

For a terminal start, set `ConnectionStrings__Hotel` to a MariaDB connection string whose database is `db_hrms`. Run `dotnet run --project src/HRMS.Web -- --prepare`, then `dotnet run --project src/HRMS.Web`. The app uses this one connection string. It does not use a second client or legacy database.

The ERD migration and the equivalent `db/install.sql` create 58 client tables plus EF migration history. Do not import the SQL over a database that already has tables. Back up live data before later schema changes.
