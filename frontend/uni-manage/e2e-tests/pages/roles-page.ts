import { expect, type Locator, type Page } from "@playwright/test";

export class RolesPage {
    readonly page: Page;
    readonly searchInput: Locator;
    readonly addButton: Locator;
    readonly table: Locator;

    constructor(page: Page) {
        this.page = page;
        this.searchInput = page.locator(
            'input[placeholder*="vai trò"], input[placeholder*="Role"]',
        );
        this.addButton = page.getByRole("button", {
            name: /Thêm vai trò|Add Role/i,
        });
        this.table = page.locator("table");
    }

    async goto() {
        await this.page.goto("/system/roles");
    }

    async search(keyword: string) {
        await this.searchInput.fill(keyword);
        await this.page.waitForTimeout(600); // Wait for 500ms debounce
    }

    async openAddModal() {
        await this.addButton.click();
    }
}
