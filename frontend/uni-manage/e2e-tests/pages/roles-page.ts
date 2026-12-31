import { expect, type Locator, type Page } from "@playwright/test";

/**
 * Page Object Model for the System Roles & Permissions Management page.
 */
export class RolesPage {
    readonly page: Page;
    readonly header: Locator;
    readonly searchInput: Locator;
    readonly addButton: Locator;
    readonly table: Locator;
    readonly modal: Locator;
    readonly roleCodeInput: Locator;
    readonly roleNameViInput: Locator;
    readonly roleNameEnInput: Locator;
    readonly editButtons: Locator;
    readonly permissionButtons: Locator;
    readonly deleteButtons: Locator;
    readonly selectAllButton: Locator;
    readonly deselectAllButton: Locator;
    readonly saveButton: Locator;
    readonly cancelButton: Locator;

    constructor(page: Page) {
        this.page = page;
        this.header = page.getByRole("heading", { level: 1 });
        this.searchInput = page.locator(
            'input[placeholder*="vai trò"], input[placeholder*="Role"]',
        );
        this.addButton = page.getByRole("button", {
            name: /Thêm vai trò|Add Role/i,
        });
        this.table = page.getByRole("table");
        this.modal = page.getByRole("dialog");
        this.roleCodeInput = page.locator("#roleCode");
        this.roleNameViInput = page.locator("#roleNameVi");
        this.roleNameEnInput = page.locator("#roleNameEn");
        this.editButtons = page.getByRole("button", {
            name: /^Chỉnh sửa$|^Edit$/i,
        });
        this.permissionButtons = page.getByRole("button", {
            name: /^Phân quyền$|^Permissions$/i,
        });
        this.deleteButtons = page.getByRole("button", {
            name: /^Xóa$|^Delete$/i,
        });
        this.selectAllButton = this.modal.getByRole("button", {
            name: /Chọn tất cả|Select All/i,
        });
        this.deselectAllButton = this.modal.getByRole("button", {
            name: /Bỏ chọn tất cả|Deselect All/i,
        });
        this.saveButton = this.modal.getByRole("button", {
            name: /^Lưu$|^Save$/i,
        });
        this.cancelButton = this.modal.getByRole("button", {
            name: /Hủy|Cancel/i,
        });
    }

    /**
     * Navigates to the system roles management route.
     */
    async goto(): Promise<void> {
        await this.page.goto("/system/roles");
        await this.page.waitForLoadState("domcontentloaded");
    }

    /**
     * Asserts that the page header and roles table are visible.
     */
    async expectPageReady(): Promise<void> {
        await expect(this.header).toBeVisible({ timeout: 10000 });
        await expect(this.addButton).toBeVisible({ timeout: 10000 });
        await expect(this.table).toBeVisible({ timeout: 10000 });
    }

    /**
     * Fills the search keyword input and waits for the 500ms debounce window.
     */
    async search(keyword: string): Promise<void> {
        await expect(this.searchInput).toBeVisible({ timeout: 10000 });
        await this.searchInput.fill(keyword);
        await this.page.waitForTimeout(600);
    }

    /**
     * Opens the Add Role modal dialog.
     */
    async openAddModal(): Promise<void> {
        await expect(this.addButton).toBeVisible({ timeout: 10000 });
        await this.addButton.click();
        await expect(this.modal).toBeVisible({ timeout: 10000 });
    }

    /**
     * Opens the Role Permission Matrix modal for the first row.
     */
    async openFirstPermissionModal(): Promise<void> {
        const firstBtn = this.permissionButtons.first();
        await expect(firstBtn).toBeVisible({ timeout: 10000 });
        await firstBtn.click();
        await expect(this.modal).toBeVisible({ timeout: 10000 });
    }

    /**
     * Opens the delete confirmation modal for the first row.
     */
    async openFirstDeleteModal(): Promise<void> {
        const firstBtn = this.deleteButtons.first();
        await expect(firstBtn).toBeVisible({ timeout: 10000 });
        await firstBtn.click();
        await expect(this.modal).toBeVisible({ timeout: 10000 });
    }
}
