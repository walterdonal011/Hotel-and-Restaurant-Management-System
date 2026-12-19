# Current web routes

| Route | Purpose |
| --- | --- |
| `/` | Redirects to the client dashboard. |
| `/client/setup` | Creates the first administrator from the local computer. |
| `/client/login`, `/client/logout` | Staff sign-in and sign-out. |
| `/client` | Authenticated dashboard. |
| `/client/work/rooms` | Room types, rooms, housekeeping and cleaning tasks. |
| `/client/work/guests` | Guest directory and entry. |
| `/client/work/reservations` | Bookings, check-in, checkout and cancellation. |
| `/client/work/restaurant` | Dining setup, menu and POS orders. |
| `/client/work/kitchen` | Open kitchen tickets. |
| `/client/work/folios` | Folio balances and payment entry. |
| `/client/work/inventory` | Stock items and movements. |
| `/client/work/staff` | Employee accounts and roles. |
| `/client/work/property` | Property settings. |

The old `/work/...` routes are not exposed. Form actions live under `/client/work/`, require an authenticated role grant, and validate an anti-forgery token.
