import { expect, test } from "@playwright/test";

import { loginAsTestUser } from "./fixtures/auth";
import { SettingsPage } from "./pages/settings-page";

test.describe("System - Configuration Settings (TSK-SYS-QA)", () => {
    // Run serially to keep tab and filter state predictable across scenarios
    test.describe.configure({ mode: "serial" });

    let settingsPage: SettingsPage;

    test.beforeEach(async ({ page }) => {
        settingsPage = new SettingsPage(page);
        await loginAsTestUser(page);
        await settingsPage.goto();
        await settingsPage.expectPageReady();
    });

    test("TC-01: Render trang cài đặt hệ thống & tab Tham số hệ thống", async () => {
        await expect(settingsPage.header).toContainText(
            /Cài đặt hệ thống|System Settings/i,
        );
        await expect(settingsPage.parametersTab).toHaveAttribute(
            "aria-selected",
            "true",
        );
        await expect(settingsPage.searchInput).toBeVisible();
        await expect(settingsPage.refreshButton).toBeVisible();
        await expect(settingsPage.table).toBeVisible();
    });

    test("TC-02: Tìm kiếm tham số cấu hình có debounce 500ms", async () => {
        await settingsPage.search("COMPANY");
        await expect(settingsPage.searchInput).toHaveValue("COMPANY");
        await expect(settingsPage.table).toBeVisible();
    });

    test("TC-03: Lọc tham số cấu hình theo kiểu dữ liệu (dataType)", async () => {
        await settingsPage.filterByDataType(/STRING/i);
        await expect(settingsPage.table).toBeVisible();
    });

    test("TC-04: Mở modal chỉnh sửa cấu hình tham số", async () => {
        await settingsPage.openFirstEditModal();

        await expect(settingsPage.modal).toContainText(
            /Chỉnh sửa tham số cấu hình|Edit Configuration Parameter/i,
        );
        await expect(settingsPage.modalSaveButton).toBeVisible();
        await expect(settingsPage.modalCancelButton).toBeVisible();

        await settingsPage.modalCancelButton.click();
        await expect(settingsPage.modal).toBeHidden({ timeout: 5000 });
    });

    test("TC-05: Chuyển tab Thông tin công ty & kiểm tra form hồ sơ công ty", async () => {
        await settingsPage.switchToCompanyTab();

        await expect(settingsPage.companyTab).toHaveAttribute(
            "aria-selected",
            "true",
        );
        await expect(settingsPage.companyNameInput).toBeVisible();
        await expect(settingsPage.companyTaxCodeInput).toBeVisible();
        await expect(settingsPage.companyPhoneInput).toBeVisible();
        await expect(settingsPage.companyEmailInput).toBeVisible();
        await expect(settingsPage.companyAddressInput).toBeVisible();
        await expect(settingsPage.companyLogoInput).toBeVisible();
        await expect(settingsPage.companySaveButton).toBeVisible();
        await expect(settingsPage.companyRefreshButton).toBeVisible();
    });
});
