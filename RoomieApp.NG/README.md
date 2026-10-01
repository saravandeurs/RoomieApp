# RoomieApp.NG

Angular frontend for RoomieApp, generated with the Angular CLI (standalone components, 2025 file-naming style).

## Structure

- `src/app/models` — TypeScript interfaces mirroring the C# entities (`Tenant`, `Chore`, `Schedule`, `ChoreAssignment`, `TenantSummary`)
- `src/app/services` — one `HttpClient`-based service per backend controller (`TenantService`, `ChoreService`, `ScheduleService`, `OverviewService`)
- `src/app/tenant-card` / `tenant-list` — roommate cards and list page
- `src/app/chore-card` / `chore-list` — chore cards and list page
- `src/app/schedule-list` — full schedule table with a "mark complete" action
- `src/app/overview` — the assignment list (filterable by status) and the per-tenant summary, both backed by `OverviewController`
- `src/environments/environment.ts` — the API base URL (`http://localhost:5100/api`, matching `RoomieApp.API/Properties/launchSettings.json`)

## Running it

```
npm install
ng serve
```

Then open http://localhost:4200.

## Before it will show real data

This frontend calls your real RoomieApp.API — it has no demo/dummy data built in. Two things need to be true:

1. **RoomieApp.API is running** locally (`dotnet run` from the `RoomieApp.API` folder), listening on `http://localhost:5100` as configured in `launchSettings.json`.
2. **CORS is enabled on the API** so the browser allows a page served from `http://localhost:4200` to call `http://localhost:5100`. By default ASP.NET Core blocks this. Add the following to `RoomieApp.API/Program.cs`:

```csharp
// Add before builder.Build():
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add after builder.Build(), before app.UseAuthorization():
app.UseCors("AllowAngularDev");
```

Without this, every request from the Angular app will fail in the browser console with a CORS error, even though the API itself is running fine.
