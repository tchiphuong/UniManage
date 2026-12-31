using FluentValidation;
using MediatR;
using System.Text;
using UniManage.Shared.Application.Interfaces;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.SyLanguage.Queries;

#region Query

public sealed class GetLanguageListQuery : BaseListQuery, IRequest<ApiResponse<PagedResult<GetLanguageListQuery.Response>>>
{
    public string? StatusCode { get; set; }

    public sealed record Response
    {
        public string? LanguageCode { get; set; }
        public string? LanguageName { get; set; }
        public string? Icon { get; set; }
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }
    }
}

#endregion

#region Validator

public sealed class GetLanguageListQueryValidator : AbstractValidator<GetLanguageListQuery>
{
    public GetLanguageListQueryValidator()
    {
        RuleFor(x => x.PageIndex)
            .GreaterThan(0).WithMessage(string.Format(CoreResource.validation_invalidFormat, CoreResource.lbl_pageIndex));

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage(string.Format(CoreResource.validation_maxLength, CoreResource.lbl_pageSize, 100));
    }
}

#endregion

#region Handler

public sealed class GetLanguageListQueryHandler : IRequestHandler<GetLanguageListQuery, ApiResponse<PagedResult<GetLanguageListQuery.Response>>>
{
    public async Task<ApiResponse<PagedResult<GetLanguageListQuery.Response>>> Handle(GetLanguageListQuery request, CancellationToken cancellationToken)
    {
        ApiResponse<PagedResult<GetLanguageListQuery.Response>> response;

        // Initialize log data
        ApiLogModel logData = new ApiLogModel(request.HeaderInfo);
        logData.Parameter = new List<LogParamModel>
        {
            new LogParamModel(nameof(request.Keyword), request.Keyword),
            new LogParamModel(nameof(request.SearchFields), request.SearchFields),
            new LogParamModel(nameof(request.StatusCode), request.StatusCode)
        };

        using (DbContext dbContext = new DbContext())
        {
            try
            {
                var query = new StringBuilder();
                query.AppendLine($@"SELECT 
                                        LanguageCode AS {nameof(GetLanguageListQuery.Response.LanguageCode)},
                                        LanguageName AS {nameof(GetLanguageListQuery.Response.LanguageName)},
                                        Icon         AS {nameof(GetLanguageListQuery.Response.Icon)},
                                        IsDefault    AS {nameof(GetLanguageListQuery.Response.IsDefault)},
                                        IsActive     AS {nameof(GetLanguageListQuery.Response.IsActive)}
                                    FROM SyLanguages
                                    WHERE 1 = 1");

                if (!string.IsNullOrEmpty(request.StatusCode))
                {
                    query.AppendLine("AND StatusCode = @StatusCode");
                }

                var result = await dbContext.QueryPagingAsync<GetLanguageListQuery.Response>(query, request);

                response = ResponseHelper.Success(result, CoreResource.common_success);

                logData.Result = result;
                logData.ReturnCode = response.ReturnCode;
            }
            catch (Exception ex)
            {
                UniLogger.Error($"Error retrieving languages list: {ex.Message}", ex);
                response = ResponseHelper.Error<PagedResult<GetLanguageListQuery.Response>>(CoreResource.common_exceptionOccurred);

                logData.Message = ex.ToString();
                logData.IsException = true;
                logData.ReturnCode = response.ReturnCode;
            }
        }

        UniLogManager.WriteApiLog(logData);

        return response;
    }
}

#endregion





