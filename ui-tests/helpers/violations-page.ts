import { Locator, Page, expect } from '@playwright/test';

export class CspViolationsPage {
  constructor(private readonly page: Page, private readonly cmsUrl: string) {}

  /**
   * Opens the CSP violations tab in its default global context (all applications and hosts)
   * and waits for the violation list to load.
   */
  async open(): Promise<void> {
    const listLoaded = this.page.waitForResponse(
      (response) => response.url().includes('/cspreporting/reportsummary') && response.ok(),
    );
    await this.page.goto(`${this.cmsUrl}/stott.security.optimizely/administration/#csp-violations`);
    await listLoaded;
    await expect(this.page.getByRole('columnheader', { name: 'Last Violated' })).toBeVisible();
  }

  rowFor(blockedUri: string): Locator {
    return this.page.locator('table tbody tr', { hasText: blockedUri });
  }
}
