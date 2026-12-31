import { expect, type Page } from "@playwright/test";

import { LoginPage } from "../pages/login-page";

/**
 * Authenticates the current browser page using credentials from environment variables.
 * Fails fast if TEST_USERNAME or TEST_PASSWORD is missing.
 */
export async function loginAsTestUser(page: Page): Promise<void> {
    const username = process.env.TEST_USERNAME;
    const password = process.env.TEST_PASSWORD;

    if (!username || !password) {
        throw new Error(
            "Missing required environment variables: TEST_USERNAME and TEST_PASSWORD must be set before running E2E tests.",
        );
    }

    const loginPage = new LoginPage(page);
    await loginPage.goto();
    await loginPage.login(username, password);
    await expect(page).toHaveURL(/.*\/dashboard/, { timeout: 15000 });
}
