using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.MsUnit.Commands;

#region Command

public sealed class CreateUnitCommand : BaseCommand, IRequest<ApiResponse<CreateUnitCommand.Response>>
{
    public string Code { get; init; } = default!;
    public string NameVi { get; init; } = default!;
    public string NameEn { get; init; } = default!;

    public sealed class Response
    {
        public long Id { get; init; }
        public string Code { get; init; } = default!;
    }
}

#endregion

#region Validator

public sealed class CreateUnitCommandValidator : AbstractValidator<CreateUnitCommand>
{
    public CreateUnitCommandValidator()
    {
        RuleFor(x => x.Code).Cascade(CascadeMode.Stop).NotEmpty().WithMessage(string.Format(CoreI18n.validation_required, CoreI18n.lbl_code)).Length(1, 50).WithMessage(string.Format(CoreI18n.validation_length, CoreI18n.lbl_code, 1, 50)).Must(ValidationHelper.IsValidUserCode).WithMessage(CoreI18n.validation_alphanumericOnly).MustAsync(async (code, cancel) => !await IsCodeExistsAsync(code)).WithMessage(CoreI18n.validation_alreadyExists);

        RuleFor(x => x.NameVi).NotEmpty().WithMessage(string.Format(CoreI18n.validation_required, nameof(CreateUnitCommand.NameVi))).Length(1, 100).WithMessage(string.Format(CoreI18n.validation_length, nameof(CreateUnitCommand.NameVi), 1, 100));

        RuleFor(x => x.NameEn).NotEmpty().WithMessage(string.Format(CoreI18n.validation_required, nameof(CreateUnitCommand.NameEn))).Length(1, 100).WithMessage(string.Format(CoreI18n.validation_length, nameof(CreateUnitCommand.NameEn), 1, 100));
    }

    private static async Task<bool> IsCodeExistsAsync(string code)
    {
        using (var dbContext = new DbContext())
        {
            return await dbContext.Set<MsUnits>().AnyAsync(x => x.Code == code);
        }
    }
}

#endregion

#region Handler

public sealed class CreateUnitCommandHandler : IRequestHandler<CreateUnitCommand, ApiResponse<CreateUnitCommand.Response>>
{
    public async Task<ApiResponse<CreateUnitCommand.Response>> Handle(CreateUnitCommand request, CancellationToken cancellationToken)
    {
        using var dbContext = new DbContext(openTransaction: true);
        
        var unit = new MsUnits
        {
            Code = request.Code,
            NameVi = request.NameVi,
            NameEn = request.NameEn,
            CreatedBy = request.HeaderInfo!.Username,
            CreatedAt = DateTimeHelper.Now
        };

        dbContext.Set<MsUnits>().Add(unit);
        await dbContext.SaveChangesAsync(cancellationToken);
        await dbContext.CommitAsync();

        var responseData = new CreateUnitCommand.Response { Id = unit.Id, Code = unit.Code };
        var response = ResponseHelper.Success(responseData, CoreI18n.common_createSuccess);
        return response;
    }
}

#endregion






