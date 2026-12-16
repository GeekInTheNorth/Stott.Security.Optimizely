import { Locator, Page, Response, expect } from '@playwright/test';

const shortMonths = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];

function ordinal(day: number): string {
  const lastTwo = day % 100;
  if (lastTwo >= 11 && lastTwo <= 13) {
    return `${day}th`;
  }

  switch (day % 10) {
    case 1: return `${day}st`;
    case 2: return `${day}nd`;
    case 3: return `${day}rd`;
    default: return `${day}th`;
  }
}

/** Formats a date the way the delete modal's date picker displays it (`do MMM yyyy`), e.g. `8th Dec 2026`. */
export function toPickerDate(date: Date): string {
  return `${ordinal(date.getDate())} ${shortMonths[date.getMonth()]} ${date.getFullYear()}`;
}

export class ToolsPage {
  constructor(private readonly page: Page, private readonly cmsUrl: string) {}

  get deleteReportsButton(): Locator {
    return this.page.getByRole('button', { name: 'Delete Reports' });
  }

  get deleteModal(): Locator {
    return this.page.locator('.modal.show', { hasText: 'Delete CSP Violation Reports' });
  }

  get deleteDateInput(): Locator {
    return this.deleteModal.locator('#deleteViolationsBeforeDate');
  }

  async open(): Promise<void> {
    await this.page.goto(`${this.cmsUrl}/stott.security.optimizely/administration/#tools`);
    await expect(this.deleteReportsButton).toBeVisible();
  }

  async openDeleteViolationReports(): Promise<void> {
    await this.deleteReportsButton.click();
    await expect(this.deleteModal).toBeVisible();
  }

  /**
   * Types the date into the picker, then clicks elsewhere in the modal to close the calendar.
   * The picker reverts an unparseable value on blur, so checking the value afterwards proves
   * the date was accepted.
   */
  async setDeleteBeforeDate(date: Date): Promise<void> {
    const pickerValue = toPickerDate(date);
    await this.deleteDateInput.fill(pickerValue);
    await this.deleteModal.locator('.modal-title').click();
    await expect(this.page.locator('.react-datepicker-popper')).toBeHidden();
    await expect(this.deleteDateInput).toHaveValue(pickerValue);
  }

  /** Confirms the deletion and returns the DELETE response once it has completed. */
  async confirmDelete(): Promise<Response> {
    const responsePromise = this.page.waitForResponse(
      (response) => response.request().method() === 'DELETE' && response.url().includes('/cspreporting/deletereports'),
    );
    await this.deleteModal.getByRole('button', { name: 'Confirm Delete' }).click();
    const response = await responsePromise;
    await expect(this.deleteModal).toBeHidden({ timeout: 10_000 });
    return response;
  }

  async cancelDelete(): Promise<void> {
    await this.deleteModal.getByRole('button', { name: 'Cancel' }).click();
    await expect(this.deleteModal).toBeHidden({ timeout: 10_000 });
  }
}
