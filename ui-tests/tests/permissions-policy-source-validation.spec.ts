import { test, expect } from '@playwright/test';
import { env } from '../helpers/env';
import { loginToCms } from '../helpers/auth';
import { resetSystem } from '../helpers/reset';
import { PermissionsPolicyPage } from '../helpers/permissions-policy-page';

// Match the Bootstrap validation classes as whole class names.
const VALID = /(^|\s)is-valid(\s|$)/;
const INVALID = /(^|\s)is-invalid(\s|$)/;

/**
 * Covers the shared FormWildcardSourceUrl component, which validates a specific source against
 * a pattern allowing an http(s) or ws(s) scheme, an optional leading wildcard, hyphenated host
 * labels, an optional port and an optional trailing slash, but no path.
 */
test.describe('Permissions Policy specific source validation', () => {
  test.beforeEach(async ({ page, request }) => {
    await resetSystem(request);
    await loginToCms(page, env.appOneCmsUrl, env.cmsUsername, env.cmsPassword);
  });

  test('a specific source is validated against the allowed source pattern', async ({ page }) => {
    const pp = new PermissionsPolicyPage(page, env.appOneCmsUrl);
    await pp.open();
    await pp.switchToGlobal();

    const modal = await pp.openDirectiveEditor('Summarizer');
    const input = await pp.firstSpecificSourceInput(modal);

    const validSources = [
      'https://www.example.com',
      'https://*.my-site.example.com',
      'https://my-site.example.com:8443/',
      'wss://socket.my-site.example.com',
    ];

    for (const source of validSources) {
      await test.step(`accepts ${source}`, async () => {
        await input.fill(source);
        await expect(input).toHaveClass(VALID);

        await input.blur();
        await expect(input).toHaveClass(VALID);
      });
    }

    const invalidSources = [
      'not a url',
      'https://www.example.com/some/path',
      'ftp://files.example.com',
      'https://*.*.example.com',
    ];

    for (const source of invalidSources) {
      await test.step(`rejects ${source}`, async () => {
        await input.fill(source);
        await expect(input).toHaveClass(INVALID);

        await input.blur();
        await expect(input).toHaveClass(INVALID);
      });
    }

    await test.step('a valid source is lower-cased in the header preview when it loses focus', async () => {
      await input.fill('https://*.My-Site.Example.com');
      await input.blur();
      await expect(input).toHaveClass(VALID);
      await expect(modal).toContainText('summarizer=("https://*.my-site.example.com")');
    });

    await pp.cancelDirectiveEditor(modal);
  });
});
