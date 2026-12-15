# Gym Management System

A web application for running a gym. Reception staff register members and their
health records, keep the trainer list, schedule training sessions, assign
membership plans, and book members into sessions. The dashboard shows the state
of the gym on one page: how many members and trainers there are, which sessions
are running, and which plans people are on. It was built as the final project of
an ASP.NET Core MVC course, following the course document. Every page except
the home page, the login form and the access denied page requires a signed-in
user, and the management pages require the Admin role.

## Features

### Members
Registration with the health record the gym requires (height, weight, blood
type, notes), a profile page, an edit form, a delete confirmation page and a
separate health record page. The list has search over name, email, phone and
city, a gender filter, a filter for members with or without an active plan, and
pagination. The photo can be uploaded (JPG, PNG, WEBP or GIF up to 2 MB) or
given as a URL.

### Trainers
Registration, profile, edit and delete, with the specialty, the contact details
and the number of sessions each trainer runs. Search and a specialty filter on
the list.

### Sessions
Create, view, edit and delete. Every session has a description, a capacity, a
start and end time, one trainer and one category. The list shows upcoming,
ongoing and finished sessions with their booked seats, and can be filtered by
search, category and state.

### Plans
View, edit, activate and deactivate. Plans are soft-deleted through the active
flag rather than removed, so past memberships keep their history. The list has
search and an active/deactivated filter.

### Memberships
Assigning a plan to a member and cancelling it. The list shows the plan, the
start and end dates and a status that is computed from the end date, with search
and an active/expired filter.

### Bookings
Booking a member into a session, cancelling a booking and marking attendance.
The booking page splits sessions into the ones running now and the ones coming
up, and each session opens the list of members booked on it.

### Dashboard
Member, trainer, session, plan and booking counts, active memberships and their
total value, the newest members, the next sessions and how many members each
plan has. The same summary appears on the landing page.

### Authentication and roles
ASP.NET Core Identity with integer keys and an application user that carries a
first and last name. Login, logout, change password and an access denied page.

Two roles:

- **Admin** runs the gym: members, trainers, sessions, plans, memberships,
  bookings and the dashboard. Those controllers carry
  `[Authorize(Policy = AppRoles.AdminOnly)]`, a policy that requires the Admin
  role, so a signed-in member who opens one of those pages lands on the access
  denied page rather than being asked to sign in again.
- **Member** signs in, sees their own account and changes their password.

The navigation follows the same rule: a member sees Home and My account, an
administrator also sees the management pages.

The **Accounts** page (`/Account/Users`, administrators only) lists the logins
with their roles, creates an account with a role, and deletes one. The last
administrator cannot be deleted, and neither can the account you are signed in
with.

## Screenshots

The dashboard, the state of the gym on one page.

![Dashboard](docs/screenshots/dashboard.png)

Members, with search, the gender and membership filters, and pagination.

![Members](docs/screenshots/members.png)

A member's profile: contact details, health record, memberships and bookings.

![Member details](docs/screenshots/member-details.png)

Sessions, split into upcoming, ongoing and finished, with the seats booked.

![Sessions](docs/screenshots/sessions.png)

Plans, with the active flag that is used instead of deleting.

![Plans](docs/screenshots/plans.png)

Memberships, with the status computed from the end date.

![Memberships](docs/screenshots/memberships.png)

Bookings: the sessions running now and the ones coming up.

![Bookings](docs/screenshots/bookings.png)

Trainers, with the number of sessions each one runs.

![Trainers](docs/screenshots/trainers.png)

Accounts, where an administrator gives a new login its role.

![Accounts](docs/screenshots/accounts.png)

My account, the page a member lands on.

![My account](docs/screenshots/profile.png)

The sign-in page.

![Sign in](docs/screenshots/login.png)

## Architecture

The solution is split into three projects that depend in one direction only:
`PL` -> `BLL` -> `DAL`.

- **Presentation layer (`MVCGymProject.PL`)** holds the controllers, the Razor
  views, the layout and the client-side assets, plus the startup code. It does
  not talk to Entity Framework and does not contain business rules; it turns a
  request into a service call and a result into a page.
- **Business logic layer (`MVCGymProject.BLL`)** holds the services, the view
  models used by the forms, the DTOs handed to the views, the AutoMapper
  profile, and the validation and business rules. Services return a `Result`
  carrying either success or the message the user should see, so a rule
  violation never becomes an exception on a page.
- **Data access layer (`MVCGymProject.DAL`)** holds the entities, the EF Core
  context, the entity configurations, the migrations and the repository with the
  unit of work. Nothing above it sees an entity or a `DbContext`.

The split is there so that the rules can be read in one place without EF Core
noise, the pages can be changed without touching SQL, and the data model can
change without rewriting controllers.

## Technology and patterns

- ASP.NET Core MVC on .NET 10
- Entity Framework Core 10 with SQL Server
- ASP.NET Core Identity (roles, cookie authentication)
- AutoMapper 15 for entity to DTO and view model mapping
- Repository pattern (`IGenericRepository<T>`) and Unit of Work (`IUnitOfWork`)
  over `DbContext`, with dependency injection throughout
- View models for forms and DTOs for display, so entities never reach a view
- A `Result` type for business outcomes, with the messages shown to the user
- Bootstrap 5, Bootstrap Icons and a small custom stylesheet
- xUnit for the tests, with a fake unit of work instead of a database

## Running it locally

Prerequisites:

- .NET 10 SDK
- SQL Server (LocalDB, Express or Developer edition)
- The EF Core command line tool: `dotnet tool install --global dotnet-ef --version 10.*`

Steps:

```bash
git clone https://github.com/YoussefElazrk/MVCGymProject.git
cd MVCGymProject

# 1. Point the connection string at your SQL Server instance.
#    It lives in MVCGymProject.PL/appsettings.json under ConnectionStrings:DefaultConnection.
#    The default is:
#    Server=.;Database=GymDb;Trusted_Connection=True;TrustServerCertificate=True

# 2. Create the database and apply the migrations.
dotnet ef database update --project MVCGymProject.DAL --startup-project MVCGymProject.PL

# 3. Run the site.
dotnet run --project MVCGymProject.PL
```

The site starts on `http://localhost:5234`. On startup the application applies
any pending migration, creates the roles, seeds the starting data and creates
the administrator account.

### Seeded data

- **Categories**, seeded by a migration: Cardio, Strength Training, Yoga,
  Boxing, CrossFit and General Fitness.
- **Plans**, seeded on the first run when the table is empty: Basic (30 days,
  500), Premium (90 days, 1500) and Annual (365 days, 4000). The plans page has
  no create action, following the course document, so these give a new database
  something to assign.
- **Roles**: Admin and Member.
- **Administrator**: `admin@gym.local`, or the address in `SeedAdmin:Email`.
- **Demo member**: `member@gym.local`, or the address in `SeedMember:Email`. It
  exists so the Member role can be seen without creating an account first.

The two accounts are created only when they are missing. Their password comes
from `SeedAdmin:Password` and `SeedMember:Password`. When a password is not
configured, the first run generates one, writes it once to the log and creates
the account with it:

```
warn: MVCGymProject.PL.Data.DbInitializer[0]
      Created the Admin account admin@gym.local with the generated password ...
```

Sign in with it and change it from **My account**, or choose the passwords
yourself before the first run with user secrets, which stay out of the
repository:

```bash
cd MVCGymProject.PL
dotnet user-secrets init
dotnet user-secrets set "SeedAdmin:Password" "your-admin-password"
dotnet user-secrets set "SeedMember:Password" "your-member-password"
```

An existing account keeps its password: setting a different value later does not
overwrite it, it only applies to an account that does not exist yet. If the
database is unreachable the application logs a warning and still starts.

## Tests

`MVCGymProject.Tests` is an xUnit project that references `MVCGymProject.BLL`
only. There is no database and no web server in it, so the suite runs in well
under a second:

```bash
dotnet test
```

`ExampleTests.cs` holds two examples of the pattern:

- a plain unit test over `PagedResult`, the piece every list page uses to cut a
  filtered list into pages;
- a service rule tested without a database. The services take an `IUnitOfWork`,
  so the test passes `FakeUnitOfWork` from `Infrastructure/`, seeds the rows the
  rule needs, calls the service, and asserts on the returned `Result` and on
  what is left in the fake tables. `TestData` builds the entities and the real
  AutoMapper profile.

Only those two examples are written so far. The business rules under
[Business rules the system enforces](#business-rules-the-system-enforces) are
the material to write the rest from: one test per rule, named after the rule.

## Folder structure

```
MVCGymProject.slnx

MVCGymProject.DAL/
  Models/            entities: Member, Trainer, HealthRecord, Plan, Category,
                     Session, Membership, Booking, Address, BaseEntity, Identity/
  Configurations/    one EF Core configuration per entity (columns, constraints, relations)
  Data/              GymDbContext
  Repositories/      IGenericRepository<T> and its implementation, IUnitOfWork and its implementation
  Migrations/        the schema history

MVCGymProject.BLL/
  Services/Interfaces/   one interface per module
  Services/Classes/      the implementations, where the business rules live
  ViewModels/            the form models with their validation attributes
  DTOs/                  the shapes handed to the views
  Mappings/              the AutoMapper profile
  Common/                Result, ValidationRules, PagedResult
  DependencyInjection.cs registers the services

MVCGymProject.PL/
  Controllers/       Home, Account, Dashboard, Member, Trainer, Session, Plan,
                     MemberPlan, MemberSession
  Views/             one folder per controller, shared layout and partials
  Data/              DbInitializer (migrations, roles, seed data), AppRoles, MemberPhotoStorage
  Models/            the error view model
  wwwroot/           Bootstrap, icons, custom css, uploaded member photos
  Program.cs         service registration, the authorization policy, the request pipeline
  appsettings.json   connection string

MVCGymProject.Tests/
  Infrastructure/    FakeUnitOfWork, FakeRepository and TestData (mapper and builders)
  ExampleTests.cs    the two examples of the pattern

docs/screenshots/    the images used in this README
```

## Business rules the system enforces

These are checked in the services and, where they can be expressed in SQL, also
in the database.

**Members**

- Email and phone must be valid, and both are unique across members.
- The phone must be an Egyptian mobile number: `010`, `011`, `012` or `015`
  followed by eight digits. The database carries the same check as a constraint.
- A member cannot be registered without a health record.
- The join date is set automatically when the member is created.
- A member with an active booking cannot be deleted.

**Trainers**

- Email and phone must be valid and unique, with the same phone format.
- A specialty must be assigned.
- The hire date is set automatically.
- A trainer with upcoming sessions cannot be deleted.

**Sessions**

- Capacity is between 1 and 25, enforced by a database constraint as well as in
  the form.
- The end date must be after the start date.
- A valid trainer and a valid category must be assigned.
- A future session cannot be deleted.

**Plans**

- The duration is between 1 and 365 days.
- The price must be greater than zero and is stored with two decimals.
- A plan with active memberships cannot be edited or deactivated.
- Deactivating is the soft delete: the plan stays in the database.

**Memberships**

- The member and the plan must exist.
- Only an active plan can be assigned.
- A member cannot hold two active memberships at once.
- The end date is calculated from the start date plus the plan duration.
- The status is computed: active while the end date is in the future, expired
  after that.
- Only an active membership can be cancelled, and cancelling removes that
  member's memberships on that plan.

**Bookings**

- The member must have an active membership.
- The session must have a free seat.
- The same member cannot be booked twice on the same session.
- Only future sessions can be booked.
- Only bookings on future sessions can be cancelled.
- Attendance can only be marked while the session is ongoing.
- A new booking starts as not attended.
- A booking, cancellation or attendance mark is refused when the booking or the
  session does not exist.

## Notes

- The management pages are administrators only. A member account reaches its own
  profile and the change password page, nothing else.

- The plans page has no create action and the health record has no edit page,
  because the course document defines those controllers with view, edit,
  activate, deactivate and delete only.
- Deleting a member or a trainer also deletes the rows that depend on them
  (memberships, bookings, finished sessions) so that the restricted foreign keys
  in the database stay satisfied.
