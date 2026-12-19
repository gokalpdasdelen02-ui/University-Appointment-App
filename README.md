# University Appointment System

An ASP.NET Core MVC application for scheduling office hours. Faculty members publish appointment slots, students book or cancel meetings, and administrators manage accounts and monitor availability. The interface is in Turkish.

## How scheduling works

A faculty member selects a date, a time range and a slot duration. For example, a one-hour window with 15-minute slots gives students four possible start times. The application checks for existing slots with the same faculty member and start time before adding new ones.

| Role | Main actions |
| --- | --- |
| Student | Browse available future slots, book a meeting, review appointments and cancel a booking. |
| Faculty member | Create time slots in batches and review the schedule. |
| Administrator | Manage student and faculty accounts and compare booked and available slots on the dashboard. |

## Technology

- **Backend** — C#, ASP.NET Core MVC (.NET 9), cookie authentication and role-based authorization
- **Data** — Entity Framework Core 9 and SQLite
- **UI** — Razor views, Bootstrap, jQuery and Chart.js

## Run locally

Install Git and the .NET 9 SDK. From a terminal, run the following commands.

```bash
git clone https://github.com/gokalpdasdelen02-ui/University-Appointment-App.git
cd University-Appointment-App
dotnet restore
dotnet run
```

Open the local URL printed next to `Now listening on` in the terminal. Use `/Account/Login` to sign in.

On first launch, `Program.cs` uses `EnsureCreated()` to initialize the local SQLite database (`app.db`) and adds an administrator and a sample faculty account. The standard demo setup requires no separate database server or migration command.

> This is a local demonstration project. Review the sample accounts in `Program.cs` before signing in. Use fictional data and keep the demo credentials out of any public deployment.

## Try the booking flow

1. Sign in as the administrator and create a test student account.
2. Sign in as the sample faculty member and publish slots for a future date.
3. Sign in as the student, book an available slot and check that it appears in the student's appointments.
4. Cancel the booking and check the slot's availability again.

## Project structure

| Path | Responsibility |
| --- | --- |
| `Controllers/AppointmentController.cs` | Slot creation, booking, cancellation and calendar events |
| `Controllers/AccountController.cs` | Sign-in, sign-out and profile management |
| `Controllers/AdminController.cs` | Dashboard statistics |
| `Data/` and `Models/` | EF Core database context and domain entities |
| `Views/` | Razor templates for the web interface |
| `Migrations/` | EF Core migration files |
