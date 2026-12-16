# Member login and roles

- One cookie (`pj_auth`) with a `Role` claim: `Admin` (email + password, 8 hours) or `Member` (email code, 30 days sliding).
  - Admin endpoints use `[Authorize(Policy = AuthPolicies.Admin)]`, member endpoints `AuthPolicies.Member`.
  - `GET /api/me` returns the role. The React app reads it in `web/src/auth/AuthProvider.tsx`; it never reads the cookie.
- Codes: `OtpService` makes, hashes, limits and checks them. `IOtpSender` only sends them.
  - `Otp:Channel` in `appsettings.json` picks the sender. Only `Email` (Resend) is built; `Sms` stops the app at startup.
  - `Email` needs `Resend:ApiKey` and `Resend:From`, or the app does not start.
  - The limits (6 digits, 10 minutes, 5 tries, 1 per minute, 5 per hour) are in `OtpOptions`.
- Every environment, Development too, sends real emails. Locally, set the Resend settings as in [run-locally.md](run-locally.md).
- Tests replace `IOtpSender` with `FakeOtpSender`; read a code with `Factory.OtpSender.LastCodeFor(email)`.
