import { test, expect } from '@playwright/test';
import { env } from '../helpers/env';
import { loginToCms } from '../helpers/auth';
import { resetSystem } from '../helpers/reset';
import { CspSettingsPage } from '../helpers/csp-settings-page';

// Match the Bootstrap validation classes as whole class names.
const VALID = /(^|\s)is-valid(\s|$)/;
const INVALID = /(^|\s)is-invalid(\s|$)/;

/**
 * Covers the shared FormUrl component, which validates with the URL constructor while typing
 * and replaces a valid value with its normalised form when the field loses focus.
 * It is exercised through the External Report-To Endpoint field on the CSP Settings tab.
 */
test.describe('CSP Settings URL validation (External Report-To Endpoint)', () => {
  test.beforeEach(async ({ page, request }) => {
    await resetSystem(request);
    await loginToCms(page, env.appOneCmsUrl, env.cmsUsername, env.cmsPassword);
  });

  test('the endpoint URL is validated as it is typed and normalised when it loses focus', async ({ page }) => {
    const settingsPage = new CspSettingsPage(page, env.appOneCmsUrl);
    await settingsPage.open();
    await settingsPage.enableExternalReporting();

    const input = settingsPage.externalReportToInput;

    for (const url of ['https://reports.example.com/csp', 'https://reports.my-site.example.com:8443/csp-endpoint']) {
      await test.step(`accepts ${url}`, async () => {
        await input.fill(url);
        await expect(input).toHaveClass(VALID);

        await input.blur();
        await expect(input).toHaveClass(VALID);
        await expect(input).toHaveValue(url);
      });
    }

    await test.step('normalises a valid URL when it loses focus', async () => {
      await input.fill('https://Reports.Example.com');
      await expect(input).toHaveClass(VALID);

      await input.blur();
      await expect(input).toHaveClass(VALID);
      await expect(input).toHaveValue('https://reports.example.com/');
    });

    for (const value of ['not a url', 'reports.example.com', 'https://']) {
      await test.step(`rejects "${value}" and leaves it in place for correction`, async () => {
        await input.fill(value);
        await expect(input).toHaveClass(INVALID);

        await input.blur();
        await expect(input).toHaveClass(INVALID);
        await expect(input).toHaveValue(value);
      });
    }

    await test.step('clearing the field removes the validation state', async () => {
      await input.fill('');
      await expect(input).not.toHaveClass(VALID);
      await expect(input).not.toHaveClass(INVALID);
    });
  });
});
