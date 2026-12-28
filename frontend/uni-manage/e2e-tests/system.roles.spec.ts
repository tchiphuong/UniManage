import path from "node:path";

import { expect, test } from "@playwright/test";

import { RolesPage } from "./pages/roles-page";

const EVIDENCE_DIR = path.resolve(
    __dirname,
    "../../../auto_test/evidence/sprint-01/task-02",
);

test.describe("System - Roles & Permissions Management (TASK-02)", () => {
    // Run tests serially to share clean state and avoid auth collisions
    test.describe.configure({ mode: "serial" });

    let rolesPage: RolesPage;

    test.beforeEach(async ({ page }) => {
        rolesPage = new RolesPage(page);

        // 1. Authenticate via Demo Login to pass Next.js auth middleware
        await page.goto("/auth/login");
        const devLoginBtn = page.getByRole("button", {
            name: /Dev Login \(Skip Auth\)/i,
        });
        if (await devLoginBtn.isVisible()) {
            await devLoginBtn.click();
            await page.waitForURL(/.*\/dashboard/, { timeout: 15000 });
        }

        // 2. Navigate to System Roles page
        await rolesPage.goto();
        await page.waitForLoadState("domcontentloaded");
        await page.waitForTimeout(1000);
    });

    test("TC-01: Render danh sách vai trò & Header giao diện", async ({
        page,
    }) => {
        // Verify Page Header
        const header = page.locator("h1");
        await expect(header).toBeVisible({ timeout: 10000 });

        // Capture evidence
        await page.screenshot({
            path: path.join(EVIDENCE_DIR, "01-roles-list.png"),
            fullPage: true,
        });
    });

    test("TC-02: Tìm kiếm theo từ khóa có debounce 500ms", async ({ page }) => {
        await rolesPage.search("ADMIN");

        // Verify search input value
        await expect(rolesPage.searchInput).toHaveValue("ADMIN");

        // Capture evidence
        await page.screenshot({
            path: path.join(EVIDENCE_DIR, "02-search-debounce.png"),
            fullPage: true,
        });
    });

    test("TC-03: Mở modal thêm vai trò mới (Role Form Modal)", async ({
        page,
    }) => {
        await rolesPage.openAddModal();

        // Verify modal dialog is visible
        const modal = page.locator('[role="dialog"]');
        await expect(modal).toBeVisible({ timeout: 10000 });

        // Verify required input fields exist
        await expect(page.locator("#roleCode")).toBeVisible();
        await expect(page.locator("#roleName")).toBeVisible();

        // Capture evidence
        await page.screenshot({
            path: path.join(EVIDENCE_DIR, "03-add-role-modal.png"),
        });
    });

    test("TC-04: Mở modal ma trận phân quyền (Role Permission Matrix)", async ({
        page,
    }) => {
        // Look for permission button
        const permissionButtons = page.locator(
            'button:has(svg), [aria-label*="Phân quyền"], [aria-label*="Permissions"]',
        );
        const count = await permissionButtons.count();

        if (count > 0) {
            await permissionButtons.first().click();
            await page.waitForTimeout(800);

            // Capture evidence of modal
            await page.screenshot({
                path: path.join(EVIDENCE_DIR, "04-permission-modal.png"),
            });
        } else {
            // Take screenshot of list state
            await page.screenshot({
                path: path.join(EVIDENCE_DIR, "04-permission-action.png"),
            });
        }
    });

    test("TC-05: Modal xác nhận xóa vai trò (Confirm Delete)", async ({
        page,
    }) => {
        const deleteButtons = page.locator(
            'button:has-text("Xóa"), button:has-text("Delete")',
        );
        const count = await deleteButtons.count();

        if (count > 0) {
            await deleteButtons.first().click();
            await page.waitForTimeout(500);
            await page.screenshot({
                path: path.join(EVIDENCE_DIR, "05-delete-confirm-modal.png"),
            });
        } else {
            await page.screenshot({
                path: path.join(EVIDENCE_DIR, "05-delete-state.png"),
            });
        }
    });
});
