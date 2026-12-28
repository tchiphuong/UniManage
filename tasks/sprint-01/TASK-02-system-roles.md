# TASK-02: Xây Dựng Màn Hình Quản Lý Vai Trò & Phân Quyền (SyRoles)

- **Mã Task**: `TASK-02`
- **Mô-đun**: `System`
- **Người thực hiện**: Fullstack Dev / QA
- **Estimate**: `4 Story Points`
- **Trạng thái**: ✅ Done

---

## 📝 Mô Tả Công Việc

Phát triển màn hình Quản lý Vai trò (`SyRoles`) và Cây phân quyền (Permission Tree), cho phép tạo mới vai trò, gán danh sách quyền và cập nhật quyền hạn cho tài khoản.

---

## 📋 Danh Sách Sub-Tasks (Checklist)

### 1. Backend (.NET 9 CQRS)
- [x] Kiểm tra API `SyRolesController.cs` (GET `/api/v1/roles`, POST, PUT, DELETE, GET `/api/v1/roles/combobox`).
- [x] Xây dựng Command `UpdateRolePermissionsCommand` gán danh sách `PermissionCode`.
- [x] Dựng Query `GetRolePermissionsQuery` trả về ma trận phân quyền phân theo nhóm chức năng và hành động.

### 2. Frontend (Next.js 15 & HeroUI v3)
- [x] Dựng trang `app/(admin)/system/roles/page.tsx` chuẩn Feature Co-location.
- [x] Dựng component `role-permission-modal.tsx` với Checkbox phân nhóm quyền theo Function & Actions, hỗ trợ chọn tất cả / bỏ chọn tất cả.
- [x] Tạo `role-form-modal.tsx` để nhập Mã vai trò, Tên vai trò, Mô tả và Trạng thái.
- [x] Tạo `role-filters.tsx` và `role-list.tsx` kết nối qua service chuẩn `services/system/role.service.ts`.
- [x] Khai báo đầy đủ keys i18n `system.roles...` trong `vi.json` & `en.json`.
- [x] Áp dụng quy tắc 1 screen 1 file interface (`types/system/role.types.ts`).
- [x] Sử dụng 100% component thông qua `@/components/common` (Select, SelectItem, Button, Input, Modal, Checkbox) đồng bộ với nguồn mẫu `dashboard-tailwind`.

---

## 🧪 Acceptance Criteria (Điều Kiện Nghiệm Thu)

1. Hiển thị danh sách các vai trò hiện có trong CSDL với phân trang và tìm kiếm debounce 500ms.
2. Thêm mới và cập nhật vai trò thành công qua modal.
3. Cho phép tích chọn/bỏ chọn các quyền trên ma trận phân quyền và lưu thành công xuống cơ sở dữ liệu.
4. Xóa vai trò an toàn có modal xác nhận.

---

## 📸 Bằng Chứng Kiểm Thử & Nghiệm Thu (Evidence)

- Chi tiết báo cáo: [EVIDENCE-TASK-02.md](./EVIDENCE-TASK-02.md)
- Thư mục hình ảnh: [auto_test/evidence/sprint-01/task-02/](../../auto_test/evidence/sprint-01/task-02/)
- Tỉ lệ Pass: **5/5 Test Cases (100%)**

