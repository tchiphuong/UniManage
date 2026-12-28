# TASK-01: Tối Ưu & Kiểm Thử Màn Hình Quản Lý Người Dùng (SyUsers)

- **Mã Task**: `TASK-01`
- **Mô-đun**: `System`
- **Người thực hiện**: Fullstack Dev / QA
- **Estimate**: `4 Story Points`
- **Trạng thái**: ✅ Done

---

## 📝 Mô Tả Công Việc

Tối ưu hóa mã nguồn Backend (CQRS + Dapper Query) và Frontend (`app/(admin)/system/users/page.tsx`), kiểm tra các quy tắc Validation, i18n và hoàn thiện luồng Thêm/Sửa/Xóa người dùng.

---

## 📋 Danh Sách Sub-Tasks (Checklist)

### 1. Backend (.NET 9 CQRS)
- [x] Kiểm tra `SyUsersController.cs` đã khai báo Route `/api/v1/users` và attribute `[Authorize]` / `[PermissionAuthorize]`.
- [x] Đảm bảo `CreateUserCommand` và `UpdateUserCommand` triển khai `ILoggableCommand`.
- [x] Kiểm tra truy vấn danh sách `GetUserListQuery` dùng Dapper phân trang mượt mà.
- [x] Verify FluentValidation rules trong `UserCommandsValidators.cs`.

### 2. Frontend (Next.js 15 & HeroUI v3)
- [x] Kiểm tra `app/(admin)/system/users/page.tsx` sử dụng đúng `useApiHandler()`.
- [x] Đảm bảo UI components bọc từ `@/components/common` (không import thô từ heroui).
- [x] Kiểm tra ô tìm kiếm Username/Email dùng `useDebounce` (500ms).
- [x] Verify đủ keys dịch trong `messages/vi.json` & `messages/en.json`.
- [x] Dọn dẹp component cũ `user-form-modal.tsx`, chuẩn hóa 1 screen 1 file interface (`types/system/user.types.ts`).

---

## 🧪 Acceptance Criteria (Điều Kiện Nghiệm Thu)

1. Giao diện render danh sách người dùng phân trang chính xác.
2. Tìm kiếm theo từ khóa hiển thị đúng kết quả sau 500ms debounce.
3. Tạo mới thành công người dùng và tự động refresh danh sách.
4. Xóa người dùng có bật Modal xác nhận và thông báo thành công.
