# Architecture Notes

Angular SPA → ASP.NET Core controllers → application services → EF Core → SQL Server.

- Authentication: AuthController verifies BCrypt hashes and TokenService issues four-hour JWTs containing user id, name, email and role.
- Authorization: `[Authorize]` and role policies protect event, booking and admin endpoints. Ownership checks restrict organisers to their own events.
- Domain: AppUser, Event and Booking. Booking status is Confirmed, Waitlisted or Cancelled; event status is Draft, Published, Cancelled or Completed.
- Capacity: confirmed bookings cannot exceed event capacity; overflow bookings enter FIFO waitlist. A cancellation promotes the oldest waitlisted record.
- Reporting: AdminController exposes aggregate dashboard and attendance report data.
- Configuration: connection string, JWT key and allowed frontend origin are configuration-driven. Production secrets belong in Azure App Service settings / Key Vault, not source control.


## Account, attendance and notification additions

- `AccountController` owns authenticated profile updates, password changes, and the current user's notification inbox.
- Password recovery stores only a SHA-256 hash of a random one-time token and expires it after 30 minutes. In Development, the API returns the token to support local testing. With SMTP configured, the API emails it. Configure SMTP values through environment variables/secrets, not source control.
- `Booking.Attended` and `AttendanceMarkedAt` record actual attendance. Only the Super Admin or the Organiser who owns the event can mark attendance, and only after the event ends.
- `Notification` records booking confirmation, cancellation, waitlist promotion, event cancellation, and upcoming-event reminders.
- `EventReminderService` checks hourly for confirmed bookings at published events starting within the next 24 hours. It creates one reminder per booking/event and optionally sends an email when SMTP is configured.
- Migration `20261130120000_AddAttendanceNotificationsAndPasswordFields` adds the required fields and notification table. The API applies migrations at startup; back up the database before first startup with this version.
