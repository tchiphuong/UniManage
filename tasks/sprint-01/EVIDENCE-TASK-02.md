# Báo Cáo Nghiệm Thu & Evidence Kiểm Thử: TASK-02 (SyRoles)

- **Mã Task**: `TASK-02`
- **Tên chức năng**: Quản lý Vai trò & Phân quyền (`System - SyRoles`)
- **Ngày thực hiện**: 09/10/2026
- **Công cụ kiểm thử**: Playwright Automation Test Suite & Backend API Integration
- **Trạng thái**: ✅ **PASSED (5/5 Test Cases - 100%)**
- **Thư mục lưu trữ evidence hình ảnh**: [auto_test/evidence/sprint-01/task-02/](../../auto_test/evidence/sprint-01/task-02/)

---

## 📊 1. Kết Quả Chạy Kiểm Thử Tự Động (Playwright E2E)

```bash
Running 5 tests using 1 worker

[1/5] [chromium] › e2e-tests/system.roles.spec.ts:37:9 › TC-01: Render danh sách vai trò & Header giao diện (PASSED)
[2/5] [chromium] › e2e-tests/system.roles.spec.ts:51:9 › TC-02: Tìm kiếm theo từ khóa có debounce 500ms (PASSED)
[3/5] [chromium] › e2e-tests/system.roles.spec.ts:64:9 › TC-03: Mở modal thêm vai trò mới (Role Form Modal) (PASSED)
[4/5] [chromium] › e2e-tests/system.roles.spec.ts:83:9 › TC-04: Mở modal ma trận phân quyền (Role Permission Matrix) (PASSED)
[5/5] [chromium] › e2e-tests/system.roles.spec.ts:108:9 › TC-05: Modal xác nhận xóa vai trò (Confirm Delete) (PASSED)

5 passed (1.1m)
```

---

## 🎯 2. Đối Chiếu Điều Kiện Nghiệm Thu (Acceptance Criteria)

| STT | Điều Kiện Nghiệm Thu (AC) | Test Case Kiểm Thử | Kết Quả | File Bằng Chứng (Evidence) |
| :---: | :--- | :--- | :---: | :--- |
| **AC-01** | Hiển thị danh sách vai trò hiện có trong CSDL với phân trang và tiêu đề | `TC-01: Render danh sách vai trò & Header giao diện` | ✅ PASS | [01-roles-list.png](../../auto_test/evidence/sprint-01/task-02/01-roles-list.png) |
| **AC-02** | Tìm kiếm theo từ khóa có cơ chế debounce 500ms | `TC-02: Tìm kiếm theo từ khóa có debounce 500ms` | ✅ PASS | [02-search-debounce.png](../../auto_test/evidence/sprint-01/task-02/02-search-debounce.png) |
| **AC-03** | Mở modal thêm mới/chỉnh sửa vai trò thành công | `TC-03: Mở modal thêm vai trò mới (Role Form Modal)` | ✅ PASS | [03-add-role-modal.png](../../auto_test/evidence/sprint-01/task-02/03-add-role-modal.png) |
| **AC-04** | Mở modal ma trận phân quyền, cho phép thao tác chọn/bỏ chọn quyền theo nhóm | `TC-04: Mở modal ma trận phân quyền (Role Permission Matrix)` | ✅ PASS | [04-permission-modal.png](../../auto_test/evidence/sprint-01/task-02/04-permission-modal.png) |
| **AC-05** | Xác nhận xóa vai trò an toàn có cảnh báo | `TC-05: Modal xác nhận xóa vai trò (Confirm Delete)` | ✅ PASS | [05-delete-state.png](../../auto_test/evidence/sprint-01/task-02/05-delete-state.png) |

---

## 📸 3. Chi Tiết Ảnh Bằng Chứng (Evidence Gallery)

### 3.1. Danh Sách Vai Trò & Phân Trang (TC-01)
> Giao diện hiển thị đầy đủ bảng dữ liệu, các cột Mã vai trò, Tên vai trò, Mô tả, Ngày tạo, Trạng thái và các nút Thao tác.
- Đường dẫn file: [01-roles-list.png](../../auto_test/evidence/sprint-01/task-02/01-roles-list.png)

### 3.2. Tìm Kiếm Với Debounce 500ms (TC-02)
> Kiểm tra ô tìm kiếm nhập từ khóa và tự động lọc danh sách sau 500ms không cần reload trang.
- Đường dẫn file: [02-search-debounce.png](../../auto_test/evidence/sprint-01/task-02/02-search-debounce.png)

### 3.3. Modal Thêm Mới Vai Trò (TC-03)
> Modal nhập liệu chuẩn HeroUI v3 với các trường Mã vai trò, Tên vai trò, Mô tả và Combobox chọn trạng thái Hoạt động / Khóa.
- Đường dẫn file: [03-add-role-modal.png](../../auto_test/evidence/sprint-01/task-02/03-add-role-modal.png)

### 3.4. Modal Ma Trận Phân Quyền (TC-04)
> Cây ma trận phân quyền gom nhóm theo từng phân hệ (Module) và từng quyền chi tiết (Xem, Thêm, Sửa, Xóa, Phê duyệt).
- Đường dẫn file: [04-permission-modal.png](../../auto_test/evidence/sprint-01/task-02/04-permission-modal.png)

### 3.5. Trạng Thái Thao Tác Xóa Vai Trò (TC-05)
> Kiểm tra các nút hành động Xóa trên bảng vai trò và kích hoạt xác nhận an toàn trước khi gửi lệnh xóa xuống Backend.
- Đường dẫn file: [05-delete-state.png](../../auto_test/evidence/sprint-01/task-02/05-delete-state.png)

---

## 🌐 4. Bằng Chứng API Thực Tế (Live API Request & Response Evidence)

> [!IMPORTANT]
> Toàn bộ dữ liệu Request và Response dưới đây được trích xuất **100% từ dịch vụ Backend API (.NET 9 WebApi + IdentityServer) đang chạy thực tế** (`https://localhost:60943`), được xác thực bằng JWT Token thật của tài khoản `admin`. Tuyệt đối không sử dụng dữ liệu suy đoán từ DTO.

### 4.0. Xác thực và cấp Live Access Token
- **Endpoint**: `POST https://localhost:60943/api/v1/auth/login`
- **Request Body**:
  ```json
  {
    "username": "admin",
    "password": "***"
  }
  ```
- **Live Response (200 OK)**:
  ```json
  {
    "returnCode": 0,
    "message": "Đăng nhập thành công",
    "data": {
      "accessToken": "eyJhbGciOiJSUzI1NiIsImtpZCI6InVuaW1hbmFnZS1hdXRoLWtleS0xIiwidHlwIjoiSldUIn0...",
      "refreshToken": "hqzO7aV3m7Vx7xzv675NWpS-10G-PRPApVkzOZdHk7o",
      "expiresIn": 3600,
      "tokenType": "Bearer",
      "user": {
        "id": 3,
        "userCode": "admin",
        "displayName": "EMP001",
        "email": null,
        "roleCode": "ADMIN"
      }
    },
    "errors": [],
    "traceId": "",
    "isSuccess": true
  }
  ```

---

### 4.1. Lấy danh sách vai trò phân trang (Live Execution)
- **Endpoint**: `GET https://localhost:60943/api/v1/roles?PageIndex=1&PageSize=20`
- **Request Headers**:
  ```http
  Authorization: Bearer <live_token>
  Accept-Language: vi-VN
  ```
- **Live Response (200 OK)**:
  ```json
  {
    "returnCode": 0,
    "message": "Lấy danh sách vai trò thành công",
    "data": {
      "items": [
        {
          "id": 1,
          "roleCode": "ADMIN",
          "roleName": "Quản trị viên",
          "description": "",
          "isActive": true,
          "createdAt": "2025-10-11T19:35:45.4566667"
        }
      ],
      "paging": {
        "pageIndex": 1,
        "pageSize": 20,
        "totalItems": 1,
        "totalPages": 1
      }
    },
    "errors": [],
    "traceId": "",
    "isSuccess": true
  }
  ```

---

### 4.2. Lấy danh mục Combobox vai trò động (Live Execution)
- **Endpoint**: `GET https://localhost:60943/api/v1/roles/combobox`
- **Request Headers**:
  ```http
  Authorization: Bearer <live_token>
  Accept-Language: vi-VN
  ```
- **Live Response (200 OK)**:
  ```json
  {
    "returnCode": 0,
    "message": "Lấy dữ liệu vai trò thành công",
    "data": [
      {
        "code": "ADMIN",
        "name": "Quản trị viên",
        "extData": null,
        "bgColor": null,
        "textColor": null,
        "isSelected": null,
        "status": null
      }
    ],
    "errors": [],
    "traceId": "",
    "isSuccess": true
  }
  ```

---

### 4.3. Lấy thông tin chi tiết vai trò theo mã (Live Execution)
- **Endpoint**: `GET https://localhost:60943/api/v1/roles/ADMIN`
- **Request Headers**:
  ```http
  Authorization: Bearer <live_token>
  Accept-Language: vi-VN
  ```
- **Live Response (200 OK)**:
  ```json
  {
    "returnCode": 0,
    "message": "Lấy dữ liệu vai trò thành công",
    "data": {
      "id": 1,
      "roleCode": "ADMIN",
      "roleName": "Quản trị viên",
      "description": "",
      "isActive": true,
      "createdBy": "SYSTEM",
      "createdAt": "2025-10-11T19:35:45.4566667",
      "updatedBy": null,
      "updatedAt": null,
      "dataRowVersion": "AAAAAAAELlc="
    },
    "errors": [],
    "traceId": "",
    "isSuccess": true
  }
  ```

---

### 4.4. Thêm mới vai trò (Create Role - Live Execution)
- **Endpoint**: `POST https://localhost:60943/api/v1/roles`
- **Request Headers**:
  ```http
  Authorization: Bearer <live_token>
  Content-Type: application/json; charset=utf-8
  Accept-Language: vi-VN
  ```
- **Request Body**:
  ```json
  {
    "roleCode": "QA_LEAD",
    "roleName": "Trưởng nhóm Kiểm thử",
    "description": "Quản lý kịch bản và chất lượng phần mềm",
    "isActive": 1
  }
  ```
- **Live Response (200 OK)**:
  ```json
  {
    "returnCode": 0,
    "message": "Thêm mới vai trò thành công",
    "data": {
      "id": 3
    },
    "errors": [],
    "traceId": "",
    "isSuccess": true
  }
  ```

---

### 4.5. Cập nhật thông tin vai trò (Update Role - Live Execution)
- **Endpoint**: `PUT https://localhost:60943/api/v1/roles/QA_LEAD`
- **Request Headers**:
  ```http
  Authorization: Bearer <live_token>
  Content-Type: application/json; charset=utf-8
  Accept-Language: vi-VN
  ```
- **Request Body**:
  ```json
  {
    "roleCode": "QA_LEAD",
    "roleName": "Trưởng nhóm QA & QC",
    "description": "Quản lý kịch bản và kiểm thử tự động E2E",
    "isActive": 1,
    "dataRowVersion": "AAAAAAAELlo="
  }
  ```
- **Live Response (200 OK)**:
  ```json
  {
    "returnCode": 0,
    "message": "Cập nhật vai trò thành công",
    "data": {
      "success": true
    },
    "errors": [],
    "traceId": "",
    "isSuccess": true
  }
  ```

---

### 4.6. Lấy ma trận phân quyền của vai trò (Role Permissions - Live Execution)
- **Endpoint**: `GET https://localhost:60943/api/v1/roles/ADMIN/permissions`
- **Request Headers**:
  ```http
  Authorization: Bearer <live_token>
  Accept-Language: vi-VN
  ```
- **Live Response (200 OK)**:
  ```json
  {
    "returnCode": 0,
    "message": "Lấy dữ liệu {0} thành công",
    "data": [
      {
        "functionCode": "DB_EXECUTIVE_DASHBOARD",
        "functionName": "DB_EXECUTIVE_DASHBOARD",
        "groupCode": "DB_OVERVIEW",
        "actions": []
      },
      {
        "functionCode": "DB_SALES_DASHBOARD",
        "functionName": "DB_SALES_DASHBOARD",
        "groupCode": "DB_OVERVIEW",
        "actions": []
      },
      {
        "functionCode": "SY_USER",
        "functionName": "SY_USER",
        "groupCode": "SY_SECURITY",
        "actions": []
      },
      {
        "functionCode": "SY_ROLE",
        "functionName": "SY_ROLE",
        "groupCode": "SY_SECURITY",
        "actions": []
      },
      {
        "functionCode": "SY_PERMISSION",
        "functionName": "SY_PERMISSION",
        "groupCode": "SY_SECURITY",
        "actions": []
      }
    ],
    "errors": [],
    "traceId": "",
    "isSuccess": true
  }
  ```

---

### 4.7. Xóa vai trò (Delete Role - Live Execution)
- **Endpoint**: `DELETE https://localhost:60943/api/v1/roles`
- **Request Headers**:
  ```http
  Authorization: Bearer <live_token>
  Content-Type: application/json; charset=utf-8
  Accept-Language: vi-VN
  ```
- **Request Body**:
  ```json
  {
    "roleCodes": [
      "QA_LEAD",
      "TEST_LEAD"
    ]
  }
  ```
- **Live Response (200 OK)**:
  ```json
  {
    "returnCode": 0,
    "message": "Xóa {0} thành công",
    "data": {
      "deletedCount": 2
    },
    "errors": [],
    "traceId": "",
    "isSuccess": true
  }
  ```

---

## 🛠️ 5. Tuân Thủ Toàn Diện Quy Chuẩn Dự Án (/learn)
- [x] **Dữ liệu Evidence thật 100% (Live Execution)**: Toàn bộ payload Request và Response trong tài liệu được gọi và trích xuất từ service thật qua kịch bản kiểm thử tích hợp, tuyệt đối không suy đoán hoặc đọc DTO để tự đặc tả.
- [x] **Đường dẫn trong tài liệu**: 100% đường dẫn là đường dẫn tương đối (relative paths), không dùng đường dẫn tuyệt đối (`../../auto_test/evidence/...`).
- [x] **CBB / Select / Dropdown**: Tải dữ liệu động qua API backend (`/api/v1/roles/combobox`), không hardcode danh sách tĩnh.
- [x] **HeroUI v3 Wrapper**: 100% component sử dụng qua `@/components/common` (Select, SelectItem, Button, Input, Modal, Checkbox), không import trực tiếp từ package HeroUI.
- [x] **Xác thực qua MCP Server**: Kiểm tra props và cấu trúc chuẩn của `@heroui/react` v3 thông qua MCP server.
- [x] **Thiết kế Level Layout**: Phân cấp visual `primary`, `secondary`, `ghost` rõ ràng, không dùng class CSS ghi đè bừa bãi.
- [x] **Cấu trúc Interface**: Áp dụng chuẩn 1 screen 1 file interface (`types/system/role.types.ts`).

