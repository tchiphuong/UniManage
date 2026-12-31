import { expect, test } from "@playwright/test";

import { loginAsTestUser } from "./fixtures/auth";
import { UsersPage } from "./pages/users-page";

test.describe("System - Users Management (TSK-SYS-QA)", () => {
    // Run serially to avoid session and state collisions across user scenarios
    test.describe.configure({ mode: "serial" });

    let usersPage: UsersPage;

    test.beforeEach(async ({ page }) => {
        usersPage = new UsersPage(page);
        await loginAsTestUser(page);
        await usersPage.goto();
        await usersPage.expectPageReady();
    });

    test("TC-01: Render danh sách người dùng & Header giao diện", async () => {
        await expect(usersPage.header).toContainText(
            /Quản lý người dùng|User Management/i,
        );
        await expect(usersPage.searchInput).toBeVisible();
        await expect(usersPage.addButton).toBeVisible();
        await expect(usersPage.table).toBeVisible();
    });

    test("TC-02: Tìm kiếm người dùng có debounce 500ms", async () => {
        await usersPage.search("admin");
        await expect(usersPage.searchInput).toHaveValue("admin");
        await expect(usersPage.table).toBeVisible();
    });

    test("TC-03: Mở modal thêm mới người dùng (User Form)", async () => {
        await usersPage.openAddModal();

        await expect(usersPage.usernameInput).toBeVisible();
        await expect(usersPage.emailInput).toBeVisible();
        await expect(usersPage.passwordInput).toBeVisible();
        await expect(usersPage.employeeCodeSelect).toBeVisible();
        await expect(usersPage.roleSelect).toBeVisible();
        await expect(usersPage.statusSelect).toBeVisible();
        await expect(usersPage.saveButton).toBeVisible();
        await expect(usersPage.cancelButton).toBeVisible();

        await usersPage.cancelButton.click();
        await expect(usersPage.modal).toBeHidden({ timeout: 5000 });
    });

    test("TC-04: Validation khi submit form thêm mới rỗng", async () => {
        await usersPage.openAddModal();
        await usersPage.saveButton.click();

        // Modal must remain open because required fields are empty
        await expect(usersPage.modal).toBeVisible();

        await usersPage.cancelButton.click();
        await expect(usersPage.modal).toBeHidden({ timeout: 5000 });
    });

    test("TC-05: Mở modal chỉnh sửa người dùng & kiểm tra action đổi mật khẩu", async ({
        page,
    }) => {
        await usersPage.openFirstEditModal();

        await expect(usersPage.usernameInput).toBeDisabled();
        await expect(usersPage.emailInput).toBeVisible();
        await expect(usersPage.statusSelect).toBeVisible();
        await expect(usersPage.saveButton).toBeVisible();

        await usersPage.cancelButton.click();
        await expect(usersPage.modal).toBeHidden({ timeout: 5000 });

        // Current UI triggers an informational toast for change password action
        await usersPage.triggerFirstChangePassword();
        await expect(
            page.getByText(
                /Đổi mật khẩu: Tính năng đang phát triển|Change password: Feature under development/i,
            ),
        ).toBeVisible({ timeout: 5000 });
    });

    test("TC-06: Modal xác nhận xóa người dùng (Confirm Delete)", async () => {
        await usersPage.openFirstDeleteModal();

        await expect(usersPage.modal).toContainText(
            /Bạn có chắc chắn muốn xóa người dùng này không|Are you sure you want to delete this user/i,
        );
        await expect(
            usersPage.modal.getByRole("button", { name: /^Xóa$|^Delete$/i }),
        ).toBeVisible();
        await expect(usersPage.cancelButton).toBeVisible();

        // Cancel delete to avoid mutating live test data
        await usersPage.cancelButton.click();
        await expect(usersPage.modal).toBeHidden({ timeout: 5000 });
    });
});
