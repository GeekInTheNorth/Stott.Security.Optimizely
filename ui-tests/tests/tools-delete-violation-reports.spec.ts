import { test, expect, Request } from '@playwright/test';
import { randomUUID } from 'crypto';
import { env } from '../helpers/env';
import { loginToCms } from '../helpers/auth';
import { resetSystem } from '../helpers/reset';
import { ToolsPage, toPickerDate } from '../helpers/tools-page';
import { CspViolationsPage } from '../helpers/violations-page';
import { daysAgo, seedViolations, toIsoDate, toLocalTimestamp } from '../helpers/violations';

test.describe('Tools: Delete CSP Violation Reports', () => {
  // The date chosen in the delete modal. Everything last reported on or before the end of this day is deleted.
  const deleteOnOrBefore = daysAgo(5);

  let oldViolationUri: string;
  let boundaryViolationUri: string;
  let recentViolationUri: string;

  test.beforeEach(async ({ request }) => {
    await resetSystem(request);

    const uniqueHost = `https://www.${randomUUID()}.com`;
    oldViolationUri = `${uniqueHost}/old-violation`;
    boundaryViolationUri = `${uniqueHost}/boundary-violation`;
    recentViolationUri = `${uniqueHost}/recent-violation`;

    // All three sit inside the 30-day window the violations tab displays.
    await seedViolations(request, [
      // Well before the selected date: deleted.
      { blockedUri: oldViolationUri, violatedDirective: 'script-src', lastReported: toLocalTimestamp(daysAgo(10), 12, 0) },
      // Late on the selected date itself: deleted, proving "on or before" covers the whole day.
      { blockedUri: boundaryViolationUri, violatedDirective: 'img-src', lastReported: toLocalTimestamp(deleteOnOrBefore, 23, 30) },
      // The first instant after the selected date (00:00:00 the next day): retained. This guards against the
      // end-of-day threshold being rounded up to this midnight by an imprecise SQL parameter type.
      { blockedUri: recentViolationUri, violatedDirective: 'style-src', lastReported: toLocalTimestamp(daysAgo(4), 0, 0) },
    ]);
  });

  test('the Tools tab has a red Delete Reports button that opens a modal with a date picker', async ({ page }) => {
    const toolsPage = new ToolsPage(page, env.appOneCmsUrl);

    await loginToCms(page, env.appOneCmsUrl, env.cmsUsername, env.cmsPassword);
    await toolsPage.open();

    await expect(page.getByText('Delete CSP Violation Reports', { exact: false })).toBeVisible();
    await expect(toolsPage.deleteReportsButton).toHaveClass(/btn-danger/);

    await toolsPage.openDeleteViolationReports();

    await expect(toolsPage.deleteModal.locator('.modal-title')).toHaveText('Delete CSP Violation Reports');
    await expect(toolsPage.deleteDateInput).toBeVisible();
    await expect(toolsPage.deleteDateInput).toHaveValue(toPickerDate(new Date()));

    const confirmButton = toolsPage.deleteModal.getByRole('button', { name: 'Confirm Delete' });
    await expect(confirmButton).toBeEnabled();
    await expect(confirmButton).toHaveClass(/btn-danger/);
  });

  test('deletes violation reports on or before the selected date and keeps later reports', async ({ page }) => {
    const toolsPage = new ToolsPage(page, env.appOneCmsUrl);
    const violationsPage = new CspViolationsPage(page, env.appOneCmsUrl);

    await loginToCms(page, env.appOneCmsUrl, env.cmsUsername, env.cmsPassword);

    // Sanity check: all seeded violations are visible before the delete.
    await violationsPage.open();
    await expect(violationsPage.rowFor(oldViolationUri)).toHaveCount(1);
    await expect(violationsPage.rowFor(boundaryViolationUri)).toHaveCount(1);
    await expect(violationsPage.rowFor(recentViolationUri)).toHaveCount(1);

    await toolsPage.open();
    await toolsPage.openDeleteViolationReports();
    await toolsPage.setDeleteBeforeDate(deleteOnOrBefore);
    const response = await toolsPage.confirmDelete();

    expect(response.ok()).toBe(true);
    expect(new URL(response.url()).searchParams.get('beforeDate')).toBe(toIsoDate(deleteOnOrBefore));
    expect((await response.json()).deletedCount).toBe(2);
    await expect(page.getByText('2 CSP violation report(s) were deleted.')).toBeVisible();

    // Wait for the retained row first: it proves the list has rendered, so the zero-count checks
    // below cannot pass early against the table's initial empty state.
    await violationsPage.open();
    await expect(violationsPage.rowFor(recentViolationUri)).toHaveCount(1);
    await expect(violationsPage.rowFor(oldViolationUri)).toHaveCount(0);
    await expect(violationsPage.rowFor(boundaryViolationUri)).toHaveCount(0);
  });

  test('cancelling the modal does not delete any violation reports', async ({ page }) => {
    const toolsPage = new ToolsPage(page, env.appOneCmsUrl);
    const violationsPage = new CspViolationsPage(page, env.appOneCmsUrl);

    const deleteRequests: Request[] = [];
    page.on('request', (request) => {
      if (request.method() === 'DELETE' && request.url().includes('/cspreporting/deletereports')) {
        deleteRequests.push(request);
      }
    });

    await loginToCms(page, env.appOneCmsUrl, env.cmsUsername, env.cmsPassword);
    await toolsPage.open();
    await toolsPage.openDeleteViolationReports();
    await toolsPage.setDeleteBeforeDate(deleteOnOrBefore);
    await toolsPage.cancelDelete();

    expect(deleteRequests).toHaveLength(0);

    await violationsPage.open();
    await expect(violationsPage.rowFor(oldViolationUri)).toHaveCount(1);
    await expect(violationsPage.rowFor(boundaryViolationUri)).toHaveCount(1);
    await expect(violationsPage.rowFor(recentViolationUri)).toHaveCount(1);
  });
});
