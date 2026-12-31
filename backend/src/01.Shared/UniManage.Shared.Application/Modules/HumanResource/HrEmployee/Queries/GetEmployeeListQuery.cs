namespace UniManage.Shared.Application.Modules.HrEmployee.Queries;

#region Query

/// <summary>
/// Query to get paginated list of employees with filters.
/// </summary>
public sealed class GetEmployeeListQuery : BaseListQuery, IRequest<PagedResponse<GetEmployeeListQuery.Response>>, ILoggableCommand
{
    /// <summary>
    /// Gets the optional department code filter.
    /// </summary>
    public string? DepartmentCode { get; init; }

    /// <summary>
    /// Gets the optional position code filter.
    /// </summary>
    public string? PositionCode { get; init; }

    /// <summary>
    /// Represents an employee list item response.
    /// </summary>
    public sealed record Response
    {
        /// <summary>
        /// Gets or sets the employee code.
        /// </summary>
        public string EmployeeCode { get; set; } = default!;

        /// <summary>
        /// Gets or sets the employee's full name.
        /// </summary>
        public string FullName { get; set; } = default!;

        /// <summary>
        /// Gets or sets the employee's email address.
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Gets or sets the employee's phone number.
        /// </summary>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the department code.
        /// </summary>
        public string? DepartmentCode { get; set; }

        /// <summary>
        /// Gets or sets the localized department name.
        /// </summary>
        public string? DepartmentName { get; set; }

        /// <summary>
        /// Gets or sets the position code.
        /// </summary>
        public string? PositionCode { get; set; }

        /// <summary>
        /// Gets or sets the localized position name.
        /// </summary>
        public string? PositionName { get; set; }

        /// <summary>
        /// Gets or sets the creation timestamp.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}

#endregion

#region Handler

/// <summary>
/// Handler for GetEmployeeListQuery using EF Core.
/// </summary>
public sealed class GetEmployeeListQueryHandler : IRequestHandler<GetEmployeeListQuery, PagedResponse<GetEmployeeListQuery.Response>>
{
    /// <summary>
    /// Handles retrieving a paginated list of employees.
    /// </summary>
    public async Task<PagedResponse<GetEmployeeListQuery.Response>> Handle(GetEmployeeListQuery request, CancellationToken cancellationToken)
    {
        using (var dbContext = new DbContext())
        {
            try
            {
                var query = dbContext.Set<HrEmployees>()
                    .AsNoTracking()
                    .WhereIf(!string.IsNullOrEmpty(request.DepartmentCode), e => e.DepartmentCode == request.DepartmentCode)
                    .WhereIf(!string.IsNullOrEmpty(request.PositionCode), e => e.PositionCode == request.PositionCode)
                    .WhereKeyword(request.Keyword, e => e.EmployeeCode, e => e.FullName, e => e.Email, e => e.PhoneNumber);

                var totalItems = await query.CountAsync(cancellationToken);

                var isDesc = request.SortDirection == SortDirection.Desc;
                query = (request.SortBy?.ToLowerInvariant()) switch
                {
                    "employeecode" => isDesc ? query.OrderByDescending(e => e.EmployeeCode) : query.OrderBy(e => e.EmployeeCode),
                    "fullname" => isDesc ? query.OrderByDescending(e => e.FullName) : query.OrderBy(e => e.FullName),
                    "email" => isDesc ? query.OrderByDescending(e => e.Email) : query.OrderBy(e => e.Email),
                    "departmentcode" => isDesc ? query.OrderByDescending(e => e.DepartmentCode) : query.OrderBy(e => e.DepartmentCode),
                    "positioncode" => isDesc ? query.OrderByDescending(e => e.PositionCode) : query.OrderBy(e => e.PositionCode),
                    "createdat" => isDesc ? query.OrderByDescending(e => e.CreatedAt) : query.OrderBy(e => e.CreatedAt),
                    _ => query.OrderBy(e => e.EmployeeCode)
                };

                var items = await query
                    .Skip(request.Offset)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                var departmentCodes = items
                    .Where(e => !string.IsNullOrEmpty(e.DepartmentCode))
                    .Select(e => e.DepartmentCode)
                    .Distinct()
                    .ToList();

                var positionCodes = items
                    .Where(e => !string.IsNullOrEmpty(e.PositionCode))
                    .Select(e => e.PositionCode)
                    .Distinct()
                    .ToList();

                var language = request.HeaderInfo?.Language;

                var departmentMap = departmentCodes.Count > 0
                    ? (await dbContext.Set<HrDepartments>()
                        .AsNoTracking()
                        .Where(d => departmentCodes.Contains(d.Code))
                        .ToListAsync(cancellationToken))
                        .ToDictionary(d => d.Code, d => d.GetLocalizedName(language))
                    : new Dictionary<string, string>();

                var positionMap = positionCodes.Count > 0
                    ? (await dbContext.Set<HrPositions>()
                        .AsNoTracking()
                        .Where(p => positionCodes.Contains(p.Code))
                        .ToListAsync(cancellationToken))
                        .ToDictionary(p => p.Code, p => p.GetLocalizedName(language))
                    : new Dictionary<string, string>();

                var mappedItems = items.Select(e => new GetEmployeeListQuery.Response
                {
                    EmployeeCode = e.EmployeeCode,
                    FullName = e.FullName,
                    Email = e.Email,
                    PhoneNumber = e.PhoneNumber,
                    DepartmentCode = e.DepartmentCode,
                    DepartmentName = !string.IsNullOrEmpty(e.DepartmentCode) && departmentMap.TryGetValue(e.DepartmentCode, out var deptName)
                        ? deptName
                        : null,
                    PositionCode = e.PositionCode,
                    PositionName = !string.IsNullOrEmpty(e.PositionCode) && positionMap.TryGetValue(e.PositionCode, out var posName)
                        ? posName
                        : null,
                    CreatedAt = e.CreatedAt
                }).ToList();

                var result = new PagedResult<GetEmployeeListQuery.Response>
                {
                    Items = mappedItems,
                    Paging = new PagingInfo
                    {
                        PageIndex = request.PageIndex,
                        PageSize = request.PageSize,
                        TotalItems = totalItems
                    }
                };

                return ResponseHelper.PagedSuccess(result, string.Format(CoreResource.common_listSuccess, CoreResource.entity_employee));
            }
            catch (Exception ex)
            {
                UniLogger.Error($"Error retrieving employee list: {ex.Message}", ex);
                return ResponseHelper.PagedError<GetEmployeeListQuery.Response>(CoreResource.common_error);
            }
        }
    }
}

#endregion
