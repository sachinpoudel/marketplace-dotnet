using System;
using MarketPlace.Application.Common.Interfaces.Admin;
using MarketPlace.Domain.Common.BaseErrors.Errors;
using MarketPlace.Domain.Common.ResultPattern;
using MediatR;

namespace MarketPlace.Application.Features.Admin.Users.Command.ChangeUserRole;

public class ChangeUserRoleCommandHandler(IUserAdministrationService userAdministrationService) : IRequestHandler<ChangeUserRoleCommand, Result>
{
    public async Task<Result> Handle(ChangeUserRoleCommand request, CancellationToken cancellationToken)
    {
        var result = await userAdministrationService.ChangeUserRoleAsync(request, cancellationToken); 
        if(result.IsFailure)
        {
            return Result.Failure(UserError.RoleAssignmentFailed());
        }
        return result;
    }
}
