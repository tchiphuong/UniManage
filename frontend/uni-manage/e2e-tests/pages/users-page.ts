import { expect, type Locator, type Page } from "@playwright/test";

/**
 * Page Object Model for the System Users Management page.
 */
export class UsersPage {
    readonly page: Page;
    readonly header: Locator;
    readonly searchInput: Locator;
    readonly addButton: Locator;
    readonly table: Locator;
    readonly modal: Locator;
    readonly usernameInput: Locator;
    readonly emailInput: Locator;
    readonly passwordInput: Locator;
    readonly employeeCodeSelect: Locator;
    readonly roleSelect: Locator;
    readonly statusSelect: Locator;
    readonly editButtons: Locator;
    readonly changePasswordButtons: Locator;
    readonly deleteButtons: Locator;
    readonly saveButton: Locator;
    readonly cancelButton: Locator;

    constructor(page: Page) {
        this.page = page;
        this.header = page.getByRole("heading", { level: 1 });
        this.searchInput = page.getByPlaceholder(/^Tìm kiếm$|^Search$/i);
        this.addButton = page.getByRole("button", {
            name: /Thêm người dùng|Add User/i,
        });
        this.table = page.getByRole("table");
        this.modal = page.getByRole("dialog");
        this.usernameInput = page.locator("#username");
        this.emailInput = page.locator("#email");
        this.passwordInput = page.locator("#password");
        this.employeeCodeSelect = page.locator("#employeeCode");
        this.roleSelect = page.locator("#role");
        this.statusSelect = page.locator("#status");
        this.editButtons = page.getByRole("button", {
            name: /^Chỉnh sửa$|^Edit$/i,
        });
        this.changePasswordButtons = page.getByRole("button", {
            name: /^Đổi mật khẩu$|^Change Password$/i,
        });
        this.deleteButtons = page.getByRole("button", {
            name: /^Xóa$|^Delete$/i,
        });
        this.saveButton = this.modal.getByRole("button", {
            name: /^Lưu$|^Save$/i,
        });
        this.cancelButton = this.modal.getByRole("button", {
            name: /Hủy|Cancel/i,
        });
    }

    /**
     * Navigates to the system users management route.
     */
    async goto(): Promise<void> {
        await this.page.goto("/system/users");
        await this.page.waitForLoadState("domcontentloaded");
    }

    /**
     * Asserts that the page header, add button, and users table are visible.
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
     * Opens the Add User modal dialog.
     */
    async openAddModal(): Promise<void> {
        await expect(this.addButton).toBeVisible({ timeout: 10000 });
        await this.addButton.click();
        await expect(this.modal).toBeVisible({ timeout: 10000 });
    }

    /**
     * Opens the Edit User modal dialog for the first row.
     */
    async openFirstEditModal(): Promise<void> {
        const firstBtn = this.editButtons.first();
        await expect(firstBtn).toBeVisible({ timeout: 10000 });
        await firstBtn.click();
        await expect(this.modal).toBeVisible({ timeout: 10000 });
    }

    /**
     * Triggers the Change Password action on the first row.
     */
    async triggerFirstChangePassword(): Promise<void> {
        const firstBtn = this.changePasswordButtons.first();
        await expect(firstBtn).toBeVisible({ timeout: 10000 });
        await firstBtn.click();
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
