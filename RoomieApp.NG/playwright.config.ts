import { defineConfig, devices } from '@playwright/test';

// End-to-end tests (Lecture 9, slides 16-17): a real browser clicks through the whole app,
// Angular -> API -> database, like a user would.
export default defineConfig({
  testDir: './e2e',
  use: {
    baseURL: 'http://localhost:4200',
    trace: 'on-first-retry'
  },
  projects: [
    { name: 'chromium', use: { ...devices['Desktop Chrome'] } }
  ],
  // Starts the API and Angular before the tests (or reuses them if they are already running)
  webServer: [
    {
      command: 'dotnet run --project ../RoomieApp.API',
      url: 'http://localhost:5100/api/chore',
      reuseExistingServer: true,
      timeout: 120_000
    },
    {
      command: 'npx ng serve',
      url: 'http://localhost:4200',
      reuseExistingServer: true,
      timeout: 120_000
    }
  ]
});
