# Architecture Notes

Angular SPA → ASP.NET Core controllers → application services → EF Core → SQL Server.

- Authentication: AuthController verifies BCrypt hashes and TokenService issues four-hour JWTs containing user id, name, email and role.
- Authorization: `[Authorize]` and role policies protect event, booking and admin endpoints. Ownership checks restrict organisers to their own events.
- Domain: AppUser, Event and Booking. Booking status is Confirmed, Waitlisted or Cancelled; event status is Draft, Published, Cancelled or Completed.
- Capacity: confirmed bookings cannot exceed event capacity; overflow bookings enter FIFO waitlist. A cancellation promotes the oldest waitlisted record.
- Reporting: AdminController exposes aggregate dashboard and attendance report data.
- Configuration: connection string, JWT key and allowed frontend origin are configuration-driven. Production secrets belong in Azure App Service settings / Key Vault, not source control.
