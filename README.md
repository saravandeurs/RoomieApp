# RoomieApp

RoomieApp helps roommates share household chores fairly. You can register tenants and chores,
give each chore a number of points (how heavy it is), assign chores on a schedule, and let the app
generate next month's schedule so everyone ends up with roughly the same number of points.

Exam project for **Designing & Developing**, CBS, autumn 2026.

**Source code on GitHub:** https://github.com/saravandeurs/RoomieApp

## Tech stack

| Layer    | Technology |
|----------|------------|
| Frontend | Angular 22 (standalone components), TypeScript |
| Backend  | ASP.NET Core Web API, .NET 8, JWT authentication |
| Data     | PostgreSQL (hosted on Supabase), accessed with Npgsql through a repository pattern |
| API docs | Swagger (Swashbuckle) |
| UI       | Angular Material (toolbar, buttons, form fields, icons, snackbar) |
| Tests    | xUnit + Moq + WebApplicationFactory (backend), Vitest (frontend), Playwright (E2E) |

## Project structure

```
RoomieApp/
├── RoomieApp.API/      Web API: controllers, Program.cs (CORS, Swagger, dependency injection)
├── RoomieApp.Model/    Entities (Tenant, Chore, Schedule ...) and repositories with the SQL
├── RoomieApp.NG/       Angular frontend: components, services, models
├── RoomieApp.Tests/    xUnit unit tests for the API (Moq mocks the repository)
├── database/
│   └── roomiefun.sql   Creates the tables and inserts test data
└── RoomieApp.sln
```

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (LTS) and npm
- A PostgreSQL database (we use a free [Supabase](https://supabase.com) project; a local PostgreSQL works too)

## Getting started

### 1. Create the database

Run `database/roomiefun.sql` against your PostgreSQL database
(Supabase: **SQL Editor → New query → paste → Run**; pgAdmin: **Query Tool → open file → Run**).

The script drops and recreates the tables `household`, `tenant`, `chore`, `schedule` and `users` and inserts
test data (2 households, 5 tenants, 10 chores, 38 schedule entries and one admin user). Every roommate
and every chore belongs to a household, and "Generate next month" plans each household separately. The admin password is stored as a
bcrypt hash with PostgreSQL's `pgcrypto` extension, never in plain text.

### 2. Set the connection string

The connection string is **not** stored in the repository. It is kept in .NET User Secrets, so the
database password never ends up on GitHub. From the `RoomieApp.API` folder, run:

```bash
cd RoomieApp.API
dotnet user-secrets set "ConnectionStrings:RoomieDb" "Host=<host>;Port=5432;Database=<database>;Username=<user>;Password=<password>;SSL Mode=Require;Trust Server Certificate=true"
```

Replace the values in `<...>` with your own database details (in Supabase:
**Connect → Session pooler**). Check that it was saved with `dotnet user-secrets list`.

**JWT key (optional).** The key that signs login tokens is not in the repository either. When you
run the app locally without one, the API creates a random key at start-up, so nothing needs to be
set (you just log in again after a restart). To keep the same key between restarts, set your own:

```bash
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)"
```

Outside development the API refuses to start without a key, which would then be set as an
environment variable on the server.

### 3. Install and run

```bash
cd RoomieApp.NG
npm install
npm run dev
```

`npm run dev` starts the API and the Angular app together:

| What           | URL |
|----------------|-----|
| Angular app    | http://localhost:4200 |
| Web API        | http://localhost:5100/api |
| Swagger UI     | http://localhost:5100/swagger |

### 4. Log in

All pages require login. Use the test user **admin** / **admin123**. The API returns a JWT token,
which the Angular app sends with every request (`jwt-interceptor.ts`). Without a valid token the
API answers `401 Unauthorized`. Only the admin role may manage roommates.

To run them separately: `dotnet run --project RoomieApp.API` and, in another terminal,
`cd RoomieApp.NG && ng serve`.

Stop the app with **Ctrl + C**. If you get "address already in use", an old instance is still
running: `lsof -ti tcp:4200 | xargs kill` and `lsof -ti tcp:5100 | xargs kill`.

## Running the tests

In total there are **77 tests**: 54 backend, 16 frontend and 7 end-to-end.

**Backend (xUnit + Moq).** From the root folder:

```bash
dotnet test
```

- **Unit tests** (43) cover the chore, roommate, schedule, household and overview controllers with a mocked repository (Moq): 200 / 400 / 404 / 204
  responses for get, create, update and delete, including the validation rules (chore points 1-5,
  roommate name and email, household required, schedule status, roommate and chore in the same household,
  a roommate cannot change household) on both create and update, and marking a chore as completed.
- **Integration tests** (11, `ChoreApiIntegrationTests` and `RoomieApiIntegrationTests`) start the whole
  API in memory with `WebApplicationFactory` and send real HTTP requests through to the database: login
  (401 without a token or with a wrong password), 404 for an unknown id, 400 for invalid data or a
  household that does not exist (foreign key), round trips for chores, roommates and schedules that
  clean up after themselves, and the households and overview endpoints. A test only deletes the row it
  created itself, using the id the database gave it. They need the connection string in User Secrets.
  To run only the unit tests: `dotnet test --filter "Category!=Integration"`.
- **Code coverage** (Lecture 9 target: 70-80%): **84% of the lines** and 68% of the branches in the
  API and Model projects. Measure it with `dotnet test --collect:"XPlat Code Coverage"`.

**Frontend (Angular + Vitest).** From the `RoomieApp.NG` folder:

```bash
npx ng test --watch=false
```

They cover `TenantService` (the HTTP requests, using `HttpTestingController`), the points
stepper on the Chores page (always 1-5) and the "Generate next month" generator (frequencies
are respected, points are shared fairly and households are never mixed).

**End-to-end (Playwright).** A real browser clicks through the whole app (Angular → API →
database): redirect to login, a wrong password, navigation and logout, form validation, adding and
deleting a roommate, generating next month's plan, and saving that plan and checking after a reload that the saved chores match the preview (the test deletes them again). Playwright starts the API and Angular itself if they are not already running.
From the `RoomieApp.NG` folder (first time: `npx playwright install chromium`):

```bash
npm run e2e                     # headless
npx playwright test --headed    # watch the browser click through the app
```

## API endpoints

| Resource   | Endpoints |
|------------|-----------|
| `/api/auth`     | `POST login` (no token needed) |
| `/api/household`| `GET`, `GET {id}` (read only, used for dropdowns) |
| `/api/tenant`   | `GET`, `GET {id}`, `POST`, `PUT`, `DELETE {id}` |
| `/api/chore`    | `GET`, `GET {id}`, `POST`, `PUT`, `DELETE {id}` |
| `/api/schedule` | `GET`, `GET {id}`, `GET tenant/{tenantId}`, `POST`, `PUT`, `PUT {id}/complete`, `DELETE {id}` |
| `/api/overview` | `GET` (optional `?status=`), `GET summary` |

All endpoints except login need a JWT token (`Authorization: Bearer <token>`); `/api/tenant` also
requires the admin role. All endpoints can be tried out in Swagger UI.
