# Hướng Dẫn Tạo Màn Hình Mới Từ A–Z

Tài liệu này hướng dẫn toàn bộ quy trình xây dựng 1 màn hình/module mới trên **UniManage** (Backend .NET 9 CQRS + Frontend Next.js 15 HeroUI v3 + MCP của Antigravity + Playwright E2E + Evidence).

---

## 1. Bản Đồ MCP Servers Thực Tế (Antigravity)

| MCP Server | Vai trò | Tool thường dùng |
| :--- | :--- | :--- |
| **`figma_figma` / `figcraft`** | Đọc thiết kế UI, layout, biến màu/spacing trước khi code | `get_design_context`, `get_metadata`, `get_variable_defs`, `get_screenshot` |
| **`heroui-react`** | Tra cứu chính xác API, props, compound pattern của **HeroUI v3** | `list_components`, `get_component_docs`, `get_component_source_code`, `get_component_source_styles` |
| **`chrome-devtools-mcp`** | Kiểm thử UI/Console/Network/A11y/Performance trực tiếp trên trình duyệt thật | `new_page`, `navigate_page`, `fill_form`, `click`, `take_snapshot`, `take_screenshot`, `list_console_messages`, `list_network_requests`, `get_network_request`, `lighthouse_audit` |

> Lưu ý: Workspace `.vscode/mcp.json` cũng cấu hình thêm `heroui-react`, `fetch`, `filesystem`, `memory` cho IDE.

---

## 2. Quy Trình 6 Bước Thực Chiến

### Bước 1: Phân tích nghiệp vụ & đọc thiết kế (BA + Design)
- Tra cứu trực tiếp entity trong `UniManage.Shared.Domain.Entities.Generated` để khớp 100% tên cột và kiểu dữ liệu thực tế (**cấm tự bịa field** như `Description` hoặc `IsActive` giả).
- Soạn User Story và Acceptance Criteria theo chuẩn Gherkin (`Given - When - Then`) trong `tasks/sprint-XX/`.
- Nếu có mockup Figma: gọi MCP `figma_figma` (`get_design_context`, `get_variable_defs`, `get_screenshot`) trước khi dựng giao diện.

### Bước 2: Xây dựng Backend CQRS (.NET 9)
- Tham chiếu **Golden Reference**:
  - **`SyRole`** (`Modules/System/SyRole` & `SyRolesController`) — chuẩn CRUD danh mục, hybrid EF Core + Dapper, concurrency (`DataRowVersion`), permission matrix.
  - **`SyUser`** (`Modules/System/SyUser` & `SyUsersController`) — chuẩn tài khoản, BCrypt, chống IDOR (`ChangePasswordCommand`).
- Sao chép từ 4 template chuẩn trong `.agents/skills/unimanage-backend/examples/`:
  1. `standard-command.cs` — `Create`, `Update`, `Delete`: `ILoggableCommand`, file-scoped namespace, `sealed class Response`, `using (var dbContext = new DbContext(openTransaction: true))` bên ngoài `try-catch`, ghi `UniLogger.Error(...)` khi lỗi, **cấm `throw;`**, **cấm log thủ công**.
  2. `standard-query.cs` — `GetList` (kế thừa `BaseListQuery`, trả `PagedResponse<T>`, dùng `WhereIf`/`WhereKeyword` từ `QueryableExtensions`), `GetByCode`/`GetById`, `GetCombobox` (EF Core + `GetLocalizedName`), nested **`sealed record Response`**.
  3. `standard-validators.cs` — tách đúng **2 file** `{Entity}CommandsValidators.cs` và `{Entity}QueriesValidators.cs`, check tồn tại bằng EF Core `AnyAsync()`, lấy message từ `CoreResource.*`.
  4. `standard-controller.cs` — route số nhiều bỏ prefix (`/api/v1/{entities}`), action ngắn không lặp tên entity (`GetCombobox`, `GetList`, `GetByCode`/`GetById`, `Create`, `Update`, `Delete`), gắn `[PermissionAuthorize]` và `[ProducesResponseType]`, gán `HeaderInfo = HeaderInfo`, tham số `cancellationToken`.
- Không viết lại logic cross-cutting — để **Middleware & Pipeline** xử lý:
  - `ForwardedHeaders` → `CorrelationIdMiddleware` → `ResponseCompression` → `RateLimiter` → `ExceptionHandlingMiddleware` → `SecurityHeadersMiddleware` → `CultureMiddleware` → `Routing` → `ApiLoggingMiddleware` → `StrictCors` → `Authentication` → `Authorization` → `MapControllers`.
  - MediatR `LoggingBehavior` tự động mask dữ liệu nhạy cảm (`password`, `token`, `accessToken`, `refreshToken`, `secret`, `authorization`, `pin`, `otp`) và không để lộ `ex.Message`.
- **Kiểm chứng build Backend**:
  ```powershell
  dotnet build backend\src\03.Apps\UniManage.WebApi\UniManage.WebApi.csproj --no-restore
  ```
  Yêu cầu: **0 Error(s), 0 Warning(s)**.

### Bước 3: Frontend Types, Service & i18n
- Khai báo TypeScript interface trong `frontend/uni-manage/types/{group}/{entity}.ts` khớp 100% `Response` từ Backend.
- Tạo service tại `frontend/uni-manage/services/{group}/{entity}.service.ts` dùng `apiClient` chung (`Accept: application/json`, header `Accept-Language` giải động qua `Intl.Locale`).
- Khai báo đầy đủ translation keys ở `frontend/uni-manage/messages/vi.json` và `messages/en.json` (**tuyệt đối không hardcode text** trong UI).

### Bước 4: Dựng UI HeroUI v3 (bắt buộc qua MCP `heroui-react`)
- Tuân thủ đúng thứ tự gọi MCP `heroui-react`:
  1. `list_components` để kiểm tra component tồn tại trong HeroUI v3.
  2. `get_component_docs` để xem props, API, compound pattern chính xác.
  3. (Tùy chọn) `get_component_source_code` / `get_component_source_styles` khi tạo wrapper mới.
- Quy chuẩn bắt buộc khi viết UI:
  - Import 100% component HeroUI từ `@/components/common` (nếu thiếu thì tạo wrapper trong `components/common/` và export ở `index.ts` trước).
  - Dùng `onPress` thay vì `onClick`; dùng `renderEmptyState` cho `Table`.
  - Gọi API qua `useApiHandler()`; điều kiện thành công là **`returnCode === 0`**.
  - Dùng `useDebounce` cho ô tìm kiếm; tải động dữ liệu Combobox/Select từ `/api/v1/{entity}/combobox`.
  - Co-location component đặc thù tại `app/(admin)/{group}/{entity}/components/`.

### Bước 5: Kiểm thử trực tiếp trên trình duyệt bằng `chrome-devtools-mcp`
- Khởi chạy Backend API và Frontend ở `localhost`.
- Thực hiện kiểm tra:
  1. `new_page` / `navigate_page` mở route màn hình mới.
  2. `take_snapshot` / `take_screenshot` xác minh bố cục HeroUI v3, modal và empty state.
  3. `fill_form`, `click` kiểm tra tìm kiếm debounce, thêm, sửa, xóa và đổi ngôn ngữ.
  4. `list_console_messages` xác nhận **0 runtime/hydration error**.
  5. `list_network_requests` / `get_network_request` kiểm tra `Accept-Language`, `X-Correlation-Id` và `returnCode === 0`.
  6. (Tùy chọn) `lighthouse_audit` để kiểm tra nhanh Accessibility & Performance.

### Bước 6: Playwright E2E, Evidence & Tài liệu hướng dẫn
- Tạo Page Object tại `frontend/uni-manage/e2e-tests/pages/{entity}-page.ts` và spec tại `frontend/uni-manage/e2e-tests/{group}.{entity}.spec.ts`.
- Không hardcode mật khẩu (dùng `process.env`), **không dùng nhánh `if/else` làm test pass giả**, test trọn vòng Create → Read → Update → Delete + validate lỗi + dọn dữ liệu test.
- Lưu ảnh bằng chứng vào `auto_test/evidence/sprint-XX/task-YY/`.
- Lập file nghiệm thu tại `tasks/sprint-XX/EVIDENCE-TASK-YY.md` dùng **đường dẫn tương đối** và payload **live thật** từ API.
- Viết hướng dẫn sử dụng tại `docs/manuals/{module}/{entity}.md`.

---

## 3. Nguyên Tắc "Auto > Manual" & Checklist Bàn Giao

- Ưu tiên cơ chế tự động thay vì truyền tay lặp lại:
  - **Backend**: để `HeaderInfoFilter`, `CorrelationIdMiddleware`, `SecurityHeadersMiddleware`, `ExceptionHandlingMiddleware`, `CultureMiddleware`, `ApiLoggingMiddleware` và MediatR `LoggingBehavior` tự xử lý.
  - **Frontend**: gọi `formatDate(item.createdAt)` từ `useDateFormatter()` (tự lấy locale và format mặc định), `apiClient` tự gắn `Authorization` + `Accept-Language` + `X-Correlation-Id`, `useApiHandler()` tự xử lý `returnCode` và toast lỗi.

- [ ] `dotnet build` đạt 0 Error(s), 0 Warning(s)
- [ ] Backend đạt 0 `throw;`, 0 log thủ công, 0 inline validator, file-scoped namespace
- [ ] Frontend chỉ import HeroUI qua `@/components/common`, đủ i18n `vi.json`/`en.json`, 0 mock data
- [ ] Đã kiểm tra thực tế bằng `chrome-devtools-mcp` (0 Console error, Network `returnCode === 0`)
- [ ] Đã có Playwright E2E (POM), Evidence ảnh/API thật (relative path) và tài liệu `docs/manuals/`
