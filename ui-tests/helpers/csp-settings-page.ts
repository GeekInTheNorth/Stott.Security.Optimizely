import { Locator, Page, expect } from '@playwright/test';

function escapeRegExp(value: string): string {
  return value.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
}

export class CspSettingsPage {
  constructor(private readonly page: Page, private readonly cmsUrl: string) {}

  /** Opens the CSP Settings tab in its default global context and waits for the settings to load. */
  async open(): Promise<void> {
    const settingsLoaded = this.page.waitForResponse(
      (response) => response.url().includes('/cspsettings/get') && response.ok(),
    );
    await this.page.goto(`${this.cmsUrl}/stott.security.optimizely/administration/#csp-settings`);
    await settingsLoaded;
    await expect(this.page.getByRole('button', { name: 'Save Changes' })).toBeVisible();
  }

  /**
   * The switch input for a setting. The switch labels are not associated with their inputs,
   * so the input is located through the `.form-check` wrapper holding the label text.
   */
  toggle(label: string): Locator {
    return this.page
      .locator('.form-check', { has: this.page.locator('label', { hasText: new RegExp(`^${escapeRegExp(label)}$`) }) })
      .locator('input[type="checkbox"]');
  }

  /** The URL input under the given form label, e.g. "External Report-To Endpoint". */
  urlInput(label: string): Locator {
    return this.page
      .locator('label.form-label', { hasText: new RegExp(`^${escapeRegExp(label)}$`) })
      .locator('xpath=..')
      .locator('input[type="text"]');
  }

  get externalReportToInput(): Locator {
    return this.urlInput('External Report-To Endpoint');
  }

  /** Switches on external reporting so the External Report-To Endpoint field is shown. */
  async enableExternalReporting(): Promise<void> {
    // External reporting can only be switched on while the CSP itself is enabled, and the
    // switches only reflect the stored settings once the settings response has been applied.
    await expect(this.toggle('Enable Content Security Policy (CSP)')).toBeChecked();
    await this.toggle('Use External Reporting Endpoints').check();
    await expect(this.externalReportToInput).toBeVisible();
  }
}
