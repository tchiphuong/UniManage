---
trigger: always_on
description: Mandatory coding constraints for UniManage backend (.NET 9, CQRS, EF Core + Dapper). Applied to ALL C# files.
---

# UniManage Backend Rules

## 1. Language & Documentation

- ALL code comments, XML summaries, and variable names MUST be in **English**.
- Only i18n resource files (`.resx`, `locales/*.json`) may contain Vietnamese.
- Every `public class`, `interface`, `method`, `property`, and `field` MUST have `<summary>` XML comment.

## 2. Naming Conventions & Golden Reference

- **MÔ HÌNH CHUẨN MỰC (GOLDEN REFERENCE)**:
  - `SyRole` (`Modules/System/SyRole` & `SyRolesController`): chuẩn mực cho **CRUD danh mục / hybrid EF Core + Dapper / Concurrency / Permission Matrix**.
  - `SyUser` (`Modules/System/SyUser` & `SyUsersController`): chuẩn mực cho **Account / BCrypt / chống IDOR (`ChangePasswordCommand`)**.
  - Cả 2 module đều đạt: 0 `throw;`, 0 log thủ công, file-scoped namespace, tách 2 file Validators, `[PermissionAuthorize]`, `[ProducesResponseType]`, `HeaderInfo` nhất quán.
- Models: `{Name}Model` suffix. **NEVER** use `Dto` suffix.
- Command: `VerbNounCommand` (e.g., `CreateUserCommand`).
- Query: `GetNounQuery` / `GetNounListQuery` (e.g., `GetUserListQuery`).
- **Controller Action Names**: Short REST verbs without repeating entity name (`GetList`, `GetByCode` / `GetById`, `GetCombobox`, `Create`, `Update`, `Delete`).
- **CancellationToken**: Always name the parameter `cancellationToken` consistently across Controllers and Handlers.
- **Response DTO**: Nested `public sealed class Response` (Command) or `public sealed record Response` (Query) inside Command/Query class. Avoid mixing `Result` and `Response` in new modules.
- Validator files: Bắt buộc tách riêng thành đúng 2 file `{Module}CommandsValidators.cs` (nằm trong thư mục `Commands/`) và `{Module}QueriesValidators.cs` (nằm trong thư mục `Queries/`). File Command và Query tuyệt đối KHÔNG chứa class validator inline.

## 3. Base Class Inheritance (MANDATORY)

- **Command** → `BaseCommand` (đã kế thừa `BaseModel` có `HeaderInfo [JsonIgnore]`, `ITransactionalCommand`, `ILoggableCommand` — không cần khai báo lặp).
- **Query (single item)** → `BaseQuery` (đã kế thừa `BaseModel` và `ILoggableCommand`, có sẵn `HeaderInfo [JsonIgnore]`).
- **Query (export / unpaged search & sort)** → `BaseExportQuery`.
- **Query (list/paged)** → `BaseListQuery` (kế thừa `BaseExportQuery`, bổ sung `PageIndex`, `PageSize`, `Offset`).
- **Command (import)** → `BaseImportCommand<T>`.
- **Controller** → `BaseController`. (`HeaderInfoFilter` tự inject `HeaderInfo`; chỉ gán tay khi controller tự `new` object).

## 4. Automated Logging (ILoggableCommand)

- ALL Commands and Queries MUST implement `ILoggableCommand` interface.
- **DO NOT** manually instantiate `ApiLogModel` or call `UniLogManager.WriteApiLog()` in Handlers.
- Logging is handled automatically by `LoggingBehavior` MediatR pipeline.

## 5. Database Context Scope & Exception Handling

- **MUST**: `using (var dbContext = new DbContext())` wrapping OUTSIDE `try-catch`.
- **FORBIDDEN**: `using var dbContext = ...` inside `try-catch` (loses scope for rollback).
- Write operations: `new DbContext(openTransaction: true)` with `CommitAsync()`/`RollbackAsync()`.
- Read operations: `new DbContext()` without transaction.
- **KHÔNG TRẢ EXCEPTION CHO FRONTEND (MANDATORY)**:
  - Tuyệt đối **CẤM `throw;` trong khối `catch (Exception)` của Handler**.
  - Khi bắt ngoại lệ, sau khi `await dbContext.RollbackAsync()`, Handler **bắt buộc phải trả về `ResponseHelper.Error<TResponse>(CoreResource.common_error)`** (hoặc thông điệp lỗi nghiệp vụ cụ thể).
  - Frontend luôn nhận cấu trúc phản hồi nhất quán `ApiResponse<T>` với `ReturnCode != 0` và thông điệp người dùng thân thiện, an toàn.


## 6. RESTful API Standards

- URLs MUST be **plural nouns**: `/api/v1/users`, `/api/v1/orders`.
- **FORBIDDEN**: Verb URLs like `/getList`, `/create`, `/delete`.
- All responses wrapped in `ApiResponse<T>` or `PagedResponse<T>`.
- **PAGINATION MANDATORY**: ALL list/get-list APIs MUST return `PagedResponse<T>` with pagination. NEVER return unbounded result sets. Query MUST extend `BaseListQuery` (which provides `PageIndex`, `PageSize`).

## 7. Data Access (EF Core + Dapper Hybrid)

- **EF Core**: Single entity CRUD, basic filters, `.Set<T>()` pattern.
- **Dapper**: Complex joins, aggregations, performance-critical queries.
- **Zero Hardcoding — 4 nhóm bắt buộc**:
  - **Ngôn ngữ**: Cấm hardcode `"vi"`, `"en"`, `"vi-VN"`, `"en-US"` hay `isVi = lang != "en"`. Dùng `CultureInfo`, `LocalizationHelper` và `sy_languages`.
  - **Câu thông báo**: Cấm hardcode text lỗi/thành công/label trong code. Bắt buộc lấy từ `CoreResource.*`.
  - **Tên trường**: Cấm magic string (`"Code"`, `"Status"`, `"DataRowVersion"`...) trong validation, logging, sorting. Bắt buộc dùng `nameof(Entity.Property)`.
  - **Giá trị biến / Enum / Options**: Cấm hardcode chuỗi trạng thái (`"active"`), policy (`"none"`, `"monthly"`...), data type (`"BOOL"`, `"INT"`...) hay magic number. Bắt buộc dùng `CoreCommon.Value.*` (từ `sy_commons`) hoặc `CoreConstant.*`.
- **Validators**: Use EF Core `AnyAsync()` for existence checks, NOT raw SQL.
- **Khớp 100% Schema CSDL thực tế (MANDATORY)**:
  - Mọi Command, Query, Model, Validator, Filter và Frontend Type **bắt buộc phải khớp 100% tên cột và kiểu dữ liệu với Database schema** (tra cứu trực tiếp trong `UniManage.Shared.Domain.Entities.Generated` hoặc file cấu hình `Configurations.Generated`).
  - Tuyệt đối **CẤM tự chế thuộc tính** không có trong CSDL (ví dụ: tự chế thêm `Description` khi bảng CSDL không có cột này).
  - Tuyệt đối **CẤM convert kiểu dữ liệu gượng ép / nhị phân**:
    - Cột CSDL là `varchar`/`nvarchar` (ví dụ `Status`) → bắt buộc dùng `string Status` với hằng số `CoreCommon.Value.Commonstatus.*`. Cấm tạo trường `IsActive` (kiểu `byte`, `int`, `bool`) rồi convert `IsActive == 1 ? "active" : "inactive"`.
    - Cột CSDL là `bigint` → bắt buộc dùng `long Id`. Tuyệt đối không ép kiểu `(int)` hoặc dùng `int Id`.
    - Cột CSDL lưu đa ngôn ngữ dạng `NameVi`, `NameEn` → map trực tiếp thuộc tính tương ứng, cấm tự tiện gán nhồi nhét kiểu `NameVi = Name; NameEn = Name;`.
- **Combobox & Query đơn giản trên 1 Entity (MANDATORY EF Core)**:
  - Truy vấn Combobox hoặc danh sách lọc cơ bản trên một Entity **bắt buộc phải dùng EF Core (`dbContext.Set<T>()`)**, cấm dùng Dapper viết raw SQL.
  - Sử dụng extension method `entity.GetLocalizedName(language)` để tự động phân giải tên hiển thị theo ngôn ngữ hiện tại.
- **Tái sử dụng Common Extensions (MANDATORY)**:
  - Mọi thao tác sắp xếp, lọc và phân trang trong MediatR Query Handlers **bắt buộc phải sử dụng các extension methods dùng chung** trong `UniManage.Shared.Infrastructure.Utilities` (ví dụ: `ApplySort`, `ToPagedResultAsync`, `ApplyFilter` từ `QueryableExtensions.cs`).
  - Tuyệt đối không tự viết lại logic phân trang hoặc thủ công nối chuỗi SQL/LINQ khi extension đã hỗ trợ.
- **So sánh đúng kiểu dữ liệu trong LINQ**:
  - Thuộc tính kiểu `bool` (ví dụ `IsActive`) **bắt buộc so sánh với `true`/`false`** (hoặc `!entity.IsActive`). Tuyệt đối **cấm so sánh với số nguyên** (`== 1` hoặc `== 0`).
- **Sử dụng `nameof()` chuẩn xác**:
  - Luôn dùng `nameof(Entity.PropertyName)` trực tiếp trên thuộc tính của Entity để đảm bảo type-safety khi refactor. Không dùng chuỗi tĩnh (magic strings) hoặc đặt `nameof` sai vị trí trên alias.

## 8. Code Formatting

- File-scoped namespaces only (e.g., `namespace X.Y.Z;`).
- Raw SQL strings: Each field on its own line, aligned.
- Dynamic SQL: MUST use `StringBuilder`. FORBIDDEN: string concatenation.
- Controller parameters on same line as method signature.
- `ResponseHelper` parameters on same line (extract complex objects to variables first).

## 9. Anti-Patterns (FORBIDDEN)

- Bịa đặt hoặc tự chế thuộc tính không tồn tại trong CSDL (như `Description`, `IsActive` giả).
- Tự chế convert nhị phân giữa `Status` (string) và `IsActive` (int/bool).
- Ép kiểu `bigint` (long) sang `int` trong DTO và Entity mapping.
- Dapper cho simple CRUD hoặc Combobox đơn giản khi EF Core ngắn gọn và an toàn hơn.
- Manual response objects (use `ResponseHelper`).
- MD5/SHA password hashing (use `PasswordHelper` with BCrypt).
- SQL injection via string concatenation.
- `DbSet<T>` properties in DbContext (use auto-discovery `Set<T>()`).
- Manual logging in Handlers (use `ILoggableCommand` pipeline).
- Hardcoded cache keys (declare in `CacheKeyConstant.cs`).
- Hardcode ngôn ngữ nhị phân `isVi = language != "en"` (phải dùng dynamic localization).
- Comparing `bool` properties with numeric literals (e.g., `x.IsActive == 1`).
- Reinventing paging/sorting/filtering logic instead of using `QueryableExtensions`.
- Guessing or fabricating API responses in evidence files without live execution.
- `throw;` trong Handlers làm bung Unhandled Exception 500 ra ngoài Controller/Frontend.
- Để lộ stack trace, chi tiết lỗi SQL hoặc raw exception message của hệ điều hành/database ra API response.

## 10. Mobile & Multi-Client API Compatibility (MANDATORY)

- **Backward Compatibility & Versioning (theo giai đoạn)**:
  - **Pre-Release (hiện tại — chưa có user / bản mobile thật)**: Ưu tiên thiết kế API **sạch, gọn, chuẩn hóa và khớp 100% schema DB thật**; **không giữ field giả hoặc thừa** (như `JoinDate = null`, `Status = 0` khi bảng không có cột) để giả vờ tương thích ngược.
  - **Post-Release (sau khi Go-Live v1.0 / phát hành Mobile app)**: Bắt buộc không xóa, đổi tên hoặc đổi kiểu dữ liệu field đang dùng trên `/api/v1/...`; mọi breaking change phải lên `/api/v2/...`, chỉ thêm field mới optional/nullable.
- **Stateless Auth (Không phụ thuộc Cookie)**: Mọi endpoint dùng chung cho Web & Mobile phải xác thực bằng `Authorization: Bearer <JWT>` + Refresh Token flow (không bắt buộc cookie cho native app).
- **Device & Context Headers chuẩn**: Tận dụng `HeaderInfoFilter` để nhận `Device-Id`, `Device-Type`, `App-Version`, `Session-Id`, `Accept-Language`, `X-Timezone-Offset`, `X-Correlation-Id`.
- **Uniform camelCase Envelope**: Cả response thành công lẫn lỗi (`400`, `401`, `403`, `429`, `500`) đều trả đúng cấu trúc `ApiResponse<T>` / `PagedResponse<T>` với `camelCase` (`returnCode`, `message`, `data`, `errors`, `traceId`).
- **UI-Agnostic & Localization**: Backend chỉ trả dữ liệu trung tính + nhãn đã localize theo `Accept-Language` (`GetLocalizedName`). Tuyệt đối không trả HTML, CSS class, hay chuỗi định dạng chỉ dành cho Web.
- **Mobile Bandwidth & Timezone**: Mọi list API bắt buộc phân trang (`PagedResponse<T>`), tránh trả blob/field thừa không cần thiết; ngày giờ thống nhất định dạng ISO-8601 UTC.
