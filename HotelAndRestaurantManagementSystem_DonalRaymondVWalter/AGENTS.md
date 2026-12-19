# HRMS development conventions

Build an ASP.NET Core modular monolith for one hotel, its restaurant and its employees. Keep HTTP handling in Web, workflow contracts in Application, persistence and transactional workflows in Infrastructure, and business entities in the domain project. Use EF Core migrations as the schema authority. Keep the SQL installation export aligned with the migrations.

Authorize every protected operation on the server. Individual denial takes precedence over individual grant, role grant, and default denial. Protect the final active Super Administrator. Keep guest documents private, use Identity for credentials, and supply connection configuration outside source control.

Use decimal money and explicit business dates. Serialize conflicting room assignments. Use durable unique posting references for replayable payments, room charges and inventory movements. Correct financial records by linked reversals. Support keyboard and touch access and give operational statuses text labels.

Record changed modules, schema changes, tests actually run, known limitations and next tasks in docs/DevelopmentProgress.md after every milestone.
