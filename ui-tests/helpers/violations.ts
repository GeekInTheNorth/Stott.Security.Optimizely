import { APIRequestContext, expect } from '@playwright/test';
import { env } from './env';

export interface SeedViolation {
  blockedUri: string;
  violatedDirective: string;
  /** A timestamp with no zone designator, e.g. `2026-12-08T23:30:00`. */
  lastReported: string;
  /** The site's Guid; omit for a global violation. */
  siteId?: string;
  hostName?: string;
  instances?: number;
}

/**
 * Inserts CSP violation reports with explicit LastReported values via the Sample app's
 * `/ui-tests/seed-violations` endpoint. The public reporting endpoint always stamps the
 * current time, so this is the only way to create back-dated violations.
 */
export async function seedViolations(request: APIRequestContext, violations: SeedViolation[]): Promise<void> {
  const url = `${env.appOneCmsUrl}/ui-tests/seed-violations`;
  const response = await request.post(url, { data: violations, ignoreHTTPSErrors: true });
  expect(
    response.ok(),
    `Seed endpoint at ${url} returned ${response.status()} ${response.statusText()}`,
  ).toBe(true);
}

/** Returns local midnight `daysAgo` days before today. */
export function daysAgo(days: number): Date {
  const today = new Date();
  return new Date(today.getFullYear(), today.getMonth(), today.getDate() - days);
}

function pad(value: number): string {
  return value.toString().padStart(2, '0');
}

/**
 * Formats a local date and time as `yyyy-MM-ddTHH:mm:ss` without a zone designator.
 * Violation timestamps are compared against the selected date as plain values, so the
 * seed data must not be shifted by a UTC conversion.
 */
export function toLocalTimestamp(date: Date, hours: number, minutes: number): string {
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(hours)}:${pad(minutes)}:00`;
}

/** Formats a date as `yyyy-MM-dd`, the value the UI sends as `beforeDate`. */
export function toIsoDate(date: Date): string {
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;
}
