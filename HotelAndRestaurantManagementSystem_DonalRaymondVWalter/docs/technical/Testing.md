# Testing

For MariaDB integration tests, set `HRMS_TEST_SERVER` to a local server connection such as `Server=127.0.0.1;User ID=root;Password=` and run `dotnet test src/HRMS.Tests/HRMS.Tests.csproj`. The tests create and remove isolated databases whose names begin with `hrms_test_`.

The current tests verify the ERD migration's 58 tables and 116 foreign keys, administrator bootstrap, one runtime DbContext, and the absence of legacy web routes. The previous workflow test source is retained but excluded because it targets the retired database schema.

A local HTTP walkthrough also tested account setup, room and guest creation, a reservation with check-in and checkout, room-charge posting, restaurant ordering, payment, stock movement, and role-based access. The [weekly report](../weekly/2026-W51/README.md) records the result and remaining work.
