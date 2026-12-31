import { expect, type Locator, type Page } from "@playwright/test";

/**
 * Page Object Model for the System Configuration Settings page.
 */
export class SettingsPage {
    readonly page: Page;
    readonly header: Locator;
    readonly parametersTab: Locator;
    readonly companyTab: Locator;
    readonly searchInput: Locator;
    readonly dataTypeSelect: Locator;
    readonly refreshButton: Locator;
    readonly table: Locator;
    readonly editButtons: Locator;
    readonly modal: Locator;
    readonly modalSaveButton: Locator;
    readonly modalCancelButton: Locator;
    readonly companySectionHeading: Locator;
    readonly companyNameInput: Locator;
    readonly companyTaxCodeInput: Locator;
    readonly companyPhoneInput: Locator;
    readonly companyEmailInput: Locator;
    readonly companyAddressInput: Locator;
    readonly companyLogoInput: Locator;
    readonly companySaveButton: Locator;
    readonly companyRefreshButton: Locator;

    constructor(page: Page) {
        this.page = page;
        this.header = page.getByRole("heading", { level: 1 });
        this.parametersTab = page.getByRole("tab", {
            name: /Tham số hệ thống|System Parameters/i,
        });
        this.companyTab = page.getByRole("tab", {
            name: /Thông tin công ty|Company Profile/i,
        });
        this.searchInput = page.getByPlaceholder(
            /Tìm theo mã hoặc tên tham số|Search by config code or name/i,
        );
        this.dataTypeSelect = page.getByRole("button", {
            name: /Kiểu dữ liệu|Data Type/i,
        });
        this.refreshButton = page.getByRole("button", {
            name: /Làm mới|Refresh/i,
        });
        this.table = page.getByRole("table");
        this.editButtons = page.getByRole("button", {
            name: /^Chỉnh sửa$|^Edit$/i,
        });
        this.modal = page.getByRole("dialog");
        this.modalSaveButton = this.modal.getByRole("button", {
            name: /Lưu thay đổi|Save Changes/i,
        });
        this.modalCancelButton = this.modal.getByRole("button", {
            name: /Hủy|Cancel/i,
        });
        this.companySectionHeading = page.getByRole("heading", {
            name: /Hồ sơ công ty|Company Profile/i,
        });
        this.companyNameInput = page.getByPlaceholder(
            /Nhập tên công ty|Enter company name/i,
        );
        this.companyTaxCodeInput = page.getByPlaceholder(
            /Nhập mã số thuế|Enter tax code/i,
        );
        this.companyPhoneInput = page.getByPlaceholder(
            /Nhập số điện thoại|Enter phone number/i,
        );
        this.companyEmailInput = page.getByPlaceholder(
            /Nhập địa chỉ email|Enter email address/i,
        );
        this.companyAddressInput = page.getByPlaceholder(
            /Nhập địa chỉ công ty|Enter company address/i,
        );
        this.companyLogoInput = page.getByPlaceholder(
            "https://example.com/logo.png",
        );
        this.companySaveButton = page.getByRole("button", {
            name: /Lưu thay đổi|Save Changes/i,
        });
        this.companyRefreshButton = page.getByRole("button", {
            name: /Làm mới|Refresh/i,
        });
    }

    /**
     * Navigates to the system configuration settings route.
     */
    async goto(): Promise<void> {
        await this.page.goto("/system/configuration/settings");
        await this.page.waitForLoadState("domcontentloaded");
    }

    /**
     * Asserts that the page header, both tabs, and default parameters table are visible.
     */
    async expectPageReady(): Promise<void> {
        await expect(this.header).toBeVisible({ timeout: 10000 });
        await expect(this.parametersTab).toBeVisible({ timeout: 10000 });
        await expect(this.companyTab).toBeVisible({ timeout: 10000 });
        await expect(this.table).toBeVisible({ timeout: 10000 });
    }

    /**
     * Fills the configuration search keyword input and waits for the 500ms debounce window.
     */
    async search(keyword: string): Promise<void> {
        await expect(this.searchInput).toBeVisible({ timeout: 10000 });
        await this.searchInput.fill(keyword);
        await this.page.waitForTimeout(600);
    }

    /**
     * Filters configuration parameters by dataType option.
     */
    async filterByDataType(optionName: RegExp): Promise<void> {
        await expect(this.dataTypeSelect).toBeVisible({ timeout: 10000 });
        await this.dataTypeSelect.click();
        const option = this.page.getByRole("option", { name: optionName });
        await expect(option).toBeVisible({ timeout: 5000 });
        await option.click();
    }

    /**
     * Opens the configuration edit modal for the first row.
     */
    async openFirstEditModal(): Promise<void> {
        const firstBtn = this.editButtons.first();
        await expect(firstBtn).toBeVisible({ timeout: 10000 });
        await firstBtn.click();
        await expect(this.modal).toBeVisible({ timeout: 10000 });
    }

    /**
     * Switches to the Company Profile tab and asserts that the form heading is visible.
     */
    async switchToCompanyTab(): Promise<void> {
        await this.companyTab.click();
        await expect(this.companySectionHeading).toBeVisible({
            timeout: 10000,
        });
    }
}
