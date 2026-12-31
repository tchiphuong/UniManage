using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using UniManage.Shared.Domain;
using UniManage.Shared.Resource;

namespace UniManage.Shared.Application.Modules.MsUnit.Commands;

#region Command

public sealed class UpdateUnitCommand : BaseCommand, IRequest<ApiResponse<UpdateUnitCommand.Response>>
{
    public string Code { get; set; } = default!;
    public string NameVi { get; init; } = default!;
    public string NameEn { get; init; } = default!;
    public byte[] DataRowVersion { get; init; } = default!;

    public sealed class Response
    {
        public bool Success { get; init; }
    }
}

#endregion

#region Validator

public sealed class UpdateUnitCommandValidator : AbstractValidator<UpdateUnitCommand>
{
    public UpdateUnitCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().WithMessage(string.Format(CoreResource.validation_required, CoreResource.lbl_code));

        RuleFor(x => x.NameVi).NotEmpty().WithMessage(string.Format(CoreResource.validation_required, nameof(UpdateUnitCommand.NameVi))).Length(1, 100).WithMessage(string.Format(CoreResource.validation_length, nameof(UpdateUnitCommand.NameVi), 1, 100));

        RuleFor(x => x.NameEn).NotEmpty().WithMessage(string.Format(CoreResource.validation_required, nameof(UpdateUnitCommand.NameEn))).Length(1, 100).WithMessage(string.Format(CoreResource.validation_length, nameof(UpdateUnitCommand.NameEn), 1, 100));

        RuleFor(x => x.DataRowVersion).NotEmpty().WithMessage(string.Format(CoreResource.validation_required, nameof(UpdateUnitCommand.DataRowVersion)));
    }
}

#endregion

#region Handler

public sealed class UpdateUnitCommandHandler : IRequestHandler<UpdateUnitCommand, ApiResponse<UpdateUnitCommand.Response>>
{
    public async Task<ApiResponse<UpdateUnitCommand.Response>> Handle(UpdateUnitCommand request, CancellationToken cancellationToken)
    {
        using var dbContext = new DbContext(openTransaction: true);
        
        var unit = await dbContext.Set<MsUnits>()
            .FirstOrDefaultAsync(x => x.Code == request.Code, cancellationToken);

        if (unit == null)
        {
            return ResponseHelper.NotFound<UpdateUnitCommand.Response>(CoreResource.common_notFound);
        }

        // Optimistic concurrency check
        if (request.DataRowVersion != null && !unit.DataRowVersion.SequenceEqual(request.DataRowVersion))
        {
            return ResponseHelper.Error<UpdateUnitCommand.Response>(CoreResource.common_concurrencyError);
        }

        unit.NameVi = request.NameVi;
        unit.NameEn = request.NameEn;
        unit.UpdatedBy = request.HeaderInfo!.Username;
        unit.UpdatedAt = DateTimeHelper.Now;

        await dbContext.SaveChangesAsync(cancellationToken);
        await dbContext.CommitAsync();

        var responseData = new UpdateUnitCommand.Response { Success = true };
        var response = ResponseHelper.Success(responseData, CoreResource.common_updateSuccess);
        return response;
    }
}

#endregion






