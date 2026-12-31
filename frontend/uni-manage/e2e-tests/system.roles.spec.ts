import { expect, test } from "@playwright/test";

import { loginAsTestUser } from "./fixtures/auth";
import { RolesPage } from "./pages/roles-page";

test.describe("System - Roles & Permissions Management (TSK-SYS-QA)", () => {
    // Run serially to avoid session and state collisions across role scenarios
    test.describe.configure({ mode: "serial" });

    let rolesPage: RolesPage;

    test.beforeEach(async ({ page }) => {
        rolesPage = new RolesPage(page);
        await loginAsTestUser(page);
        await rolesPage.goto();
        await rolesPage.expectPageReady();
    });

    test("TC-01: Render danh sách vai trò & Header giao diện", async () => {
        await expect(rolesPage.header).toContainText(
            /Quản lý vai trò|Role Management/i,
        );
        await expect(rolesPage.searchInput).toBeVisible();
        await expect(rolesPage.addButton).toBeVisible();
        await expect(rolesPage.table).toBeVisible();
    });

    test("TC-02: Tìm kiếm theo từ khóa có debounce 500ms", async () => {
        await rolesPage.search("ADMIN");
        await expect(rolesPage.searchInput).toHaveValue("ADMIN");
        await expect(rolesPage.table).toBeVisible();
    });

    test("TC-03: Mở modal thêm vai trò mới (Role Form Modal)", async () => {
        await rolesPage.openAddModal();

        await expect(rolesPage.roleCodeInput).toBeVisible();
        await expect(rolesPage.roleNameViInput).toBeVisible();
        await expect(rolesPage.roleNameEnInput).toBeVisible();
        await expect(rolesPage.saveButton).toBeVisible();
        await expect(rolesPage.cancelButton).toBeVisible();

        await rolesPage.cancelButton.click();
        await expect(rolesPage.modal).toBeHidden({ timeout: 5000 });
    });

    test("TC-04: Mở modal ma trận phân quyền (Role Permission Matrix)", async () => {
        await rolesPage.openFirstPermissionModal();

        await expect(rolesPage.selectAllButton).toBeVisible();
        await expect(rolesPage.deselectAllButton).toBeVisible();
        await expect(
            rolesPage.modal.getByRole("button", {
                name: /Lưu phân quyền|Save Permissions/i,
            }),
        ).toBeVisible();
        await expect(rolesPage.cancelButton).toBeVisible();

        await rolesPage.cancelButton.click();
        await expect(rolesPage.modal).toBeHidden({ timeout: 5000 });
    });

    test("TC-05: Modal xác nhận xóa vai trò (Confirm Delete)", async () => {
        await rolesPage.openFirstDeleteModal();

        await expect(rolesPage.modal).toContainText(
            /Bạn có chắc chắn muốn xóa vai trò này không|Are you sure you want to delete this role/i,
        );
        await expect(
            rolesPage.modal.getByRole("button", { name: /^Xóa$|^Delete$/i }),
        ).toBeVisible();
        await expect(rolesPage.cancelButton).toBeVisible();

        // Cancel delete to avoid mutating live test data
        await rolesPage.cancelButton.click();
        await expect(rolesPage.modal).toBeHidden({ timeout: 5000 });
    });
});
