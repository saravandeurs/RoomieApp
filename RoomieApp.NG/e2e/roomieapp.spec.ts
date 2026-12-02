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

// The most important journey: generate a plan, save it, reload the page and check that what was saved
// is exactly what the preview showed. The test deletes the chores it saved again, so real data is kept.
test('a generated plan is saved exactly as the preview showed it', async ({ page }) => {
  test.setTimeout(120_000);
  const api = 'http://localhost:5100/api';

  await login(page);
  // The API needs the same JWT token as the Angular app (Lecture 10)
  const token = await page.evaluate(() => localStorage.getItem('jwt_token'));
  const headers = { Authorization: `Bearer ${token}` };
  const getJson = async (path: string) => (await page.request.get(`${api}/${path}`, { headers })).json();

  // Remember which chores already exist, so we can find the new ones afterwards
  const before: { scheduleId: string }[] = await getJson('Schedule');
  const existingIds = new Set(before.map(s => s.scheduleId));
  try {
    await page.goto('/schedule');
    await page.getByRole('button', { name: /Generate next month/ }).click();
    await expect(page.locator('.preview-card').first()).toBeVisible();

    // Read the preview as "roommate | chore | day/month", one line per planned chore
    const previewKeys: string[] = [];
    for (const card of await page.locator('.preview-card').all()) {
      const tenantName = (await card.locator('strong').innerText()).trim();
      for (const item of await card.locator('li:not(.meta)').all()) {
        const choreName = (await item.locator('span').first().innerText()).trim();
        const dayMonth = (await item.locator('.meta').innerText()).split('·')[0].trim();
        previewKeys.push(`${tenantName} | ${choreName} | ${dayMonth}`);
      }
    }
    expect(previewKeys.length).toBeGreaterThan(0);

    // Save the plan and reload the page, so everything comes from the database again
    await page.getByRole('button', { name: 'Save plan' }).click();
    // The chores are saved one at a time, so this can take a while. When it is done, the plan closes.
    await expect(page.getByRole('heading', { name: /Plan for/ })).toHaveCount(0, { timeout: 60_000 });
    await page.reload();

    // Find the chores the save created, and describe them the same way as the preview
    const after: { scheduleId: string; tenantId: string; choreId: string; dueDate: string }[] = await getJson('Schedule');
    const created = after.filter(s => !existingIds.has(s.scheduleId));

    const tenants: { tenantId: string; name: string }[] = await getJson('Tenant');
    const chores: { choreId: string; description: string }[] = await getJson('Chore');
    const tenantName = (id: string) => tenants.find(t => t.tenantId === id)?.name ?? id;
    const choreName = (id: string) => chores.find(c => c.choreId === id)?.description ?? id;
    const savedKeys = created.map(s =>
      `${tenantName(s.tenantId)} | ${choreName(s.choreId)} | ${s.dueDate.slice(8, 10)}/${s.dueDate.slice(5, 7)}`);

    // The saved plan is the same as the preview: same chores, same roommates, same dates
    expect(savedKeys.sort()).toEqual(previewKeys.sort());
  } finally {
    // Clean up: delete only the chores this test created (also if the test failed halfway through)
    const now: { scheduleId: string }[] = await getJson('Schedule');
    for (const s of now.filter(s => !existingIds.has(s.scheduleId))) {
      await page.request.delete(`${api}/Schedule/${s.scheduleId}`, { headers });
    }
  }
});
