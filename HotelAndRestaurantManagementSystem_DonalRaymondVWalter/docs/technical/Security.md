# Access and data handling

The app accepts one MariaDB connection string for `db_hrms`. The launcher can detect a standard local XAMPP account; for a custom login, it tries to save an encrypted credential in the ignored `.local` directory. Web staff passwords are salted and hashed before storage in `staff_users`. The first account is created only from the local computer.

Protected routes check the current staff account, its property, and its role permission. Forms that change data require anti-forgery tokens. Authentication cookies are HTTP-only and use SameSite Strict. The launcher prefers local HTTPS when a trusted development certificate exists; the HTTP fallback binds to loopback.

The current payment workflow records cash, card or bank payments made outside the application. It does not collect card details or operate a payment gateway. Tax and statutory receipt requirements need review before production financial use.
