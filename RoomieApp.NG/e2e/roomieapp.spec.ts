import { test, expect, Page } from '@playwright/test';

// E2E tests: critical user journeys through the real app (Angular + API + Supabase).
// Slide 22: "Test 2-3 critical user journeys".

// Logs in through the login page, like a user (Lecture 10)
async function login(page: Page) {
  await page.goto('/login');
  await page.getByPlaceholder('Username').fill('admin');
  await page.getByPlaceholder('Password').fill('admin123');
  await page.locator('form').getByRole('button', { name: 'Login' }).click();
  await page.waitForURL('**/overview');
}

test('a user who is not logged in is sent to the login page', async ({ page }) => {
  await page.goto('/chores');

  await expect(page).toHaveURL(/\/login/);
  await expect(page.getByRole('heading', { name: 'Login' })).toBeVisible();
});

test('a wrong password shows "Login failed"', async ({ page }) => {
  await page.goto('/login');
  await page.getByPlaceholder('Username').fill('admin');
  await page.getByPlaceholder('Password').fill('wrong');
  await page.locator('form').getByRole('button', { name: 'Login' }).click();

  await expect(page.getByText('Login failed')).toBeVisible();
});

test('the toolbar navigates between the pages, and Logout logs out', async ({ page }) => {
  await login(page);

  await expect(page.locator('mat-toolbar')).toContainText('RoomieApp');

  await page.getByRole('link', { name: 'Chores' }).click();
  await expect(page.getByRole('heading', { name: 'Chores' })).toBeVisible();

  await page.getByRole('link', { name: 'Roommates' }).click();
  await expect(page.getByRole('heading', { name: 'Roommates' })).toBeVisible();

  await page.getByRole('button', { name: 'Logout' }).click();
  await expect(page).toHaveURL(/\/login/);
});

test('the roommate form shows validation errors and keeps Save disabled', async ({ page }) => {
  await login(page);
  await page.goto('/tenants');
  await page.getByRole('button', { name: '+ Add roommate' }).click();

  const save = page.getByRole('button', { name: 'Save', exact: true });
  await expect(save).toBeDisabled();

  // An invalid email shows a mat-error after leaving the field
  await page.getByLabel('Email').fill('anna@');
  await page.getByLabel('Email').blur();
  await expect(page.getByText('Enter a valid email')).toBeVisible();
  await expect(save).toBeDisabled();
});

test('a user can add a roommate and delete them again', async ({ page }) => {
  // A unique name, so the test never clashes with real data
  const name = `E2E Tester ${Date.now()}`;

  await login(page);
  await page.goto('/tenants');
  await page.getByRole('button', { name: '+ Add roommate' }).click();

  await page.getByLabel('Name', { exact: true }).fill(name);
  await page.getByLabel('Email').fill('e2e@example.com');
  await page.getByLabel('Move-in date').fill('2026-11-01');
  await page.getByRole('button', { name: 'Save', exact: true }).click();

  // The new roommate appears in the list (saved in the database and loaded again)
  const card = page.locator('app-tenant-card', { hasText: name });
  await expect(card).toBeVisible();

  // Clean up: delete them again (accept the "Are you sure?" dialog)
  page.once('dialog', dialog => dialog.accept());
  await card.getByRole('button', { name: /Delete/ }).click();
  await expect(card).toHaveCount(0);
});

test('"Generate next month" shows a plan for every roommate', async ({ page }) => {
  await login(page);
  await page.goto('/schedule');
  await page.getByRole('button', { name: /Generate next month/ }).click();

  await expect(page.getByRole('heading', { name: /Plan for/ })).toBeVisible();
  await expect(page.locator('.preview-card').first()).toBeVisible();

  // We only look at the preview and do not save, so the schedule is not changed
  await page.getByRole('button', { name: 'Cancel' }).click();
  await expect(page.getByRole('heading', { name: /Plan for/ })).toHaveCount(0);
});
