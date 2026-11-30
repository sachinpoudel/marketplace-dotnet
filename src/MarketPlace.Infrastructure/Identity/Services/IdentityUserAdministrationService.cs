using System;
using MarketPlace.Application.Common.Interfaces.Admin;
using MarketPlace.Application.Common.Models;
using MarketPlace.Application.Features.Admin.Users.Command;
using MarketPlace.Application.Features.Admin.Users.Command.ChangeUserRole;
using MarketPlace.Application.Features.Admin.Users.Command.SetUserStatus;
using MarketPlace.Application.Features.Admin.Users.Dto;
using MarketPlace.Domain.Common.BaseErrors.Errors;
using MarketPlace.Domain.Common.ResultPattern;
using MarketPlace.Infrastructure.Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace MarketPlace.Infrastructure.Identity.Services;

public class IdentityUserAdministrationService(UserManager<ApplicationUser> userManager)
    : Application.Common.Interfaces.Admin.IUserAdministrationService
{
    public async Task<Result> ChangeUserRoleAsync(
        ChangeUserRoleCommand command,
        CancellationToken cancellationToken = default
    )
    {
     var user = await userManager.FindByIdAsync(command.UserId.ToString());
        if (user == null)
        {
            return Result.Failure(UserError.UserNotFound());
        }

        var currentRoles = await userManager.GetRolesAsync(user);
        var removeResult = await userManager.RemoveFromRolesAsync(user, currentRoles);
        if (!removeResult.Succeeded)
        {
            return Result.Failure(UserError.FailedToRemoveUserFromCurrentRoles());
        }

        var addResult = await userManager.AddToRoleAsync(user, command.Role);
        if (!addResult.Succeeded)
        {
            return Result.Failure(UserError.FailedToAddUserToNewRole());
        }

        return Result.Success();
    }

    public async Task<Result<PaginatedList<UserDto>>> GetUsersAsync(
        UserQuery query,
        CancellationToken cancellationToken = default
    )
    {
        var users = await userManager
            .Users.Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(u => new UserDto(
                u.Id,
                u.FirstName,
                u.LastName,
                u.Email,
                userManager.GetRolesAsync(u).Result.FirstOrDefault() ?? "User"
            ))
            .ToListAsync(cancellationToken);
        return Result<PaginatedList<UserDto>>.Success(new PaginatedList<UserDto>(users, query.PageNumber, query.PageSize)); 
    }

    public Task<Result> SetUserStatusAsync(
        SetUserStatusCommand command,
        CancellationToken cancellationToken = default
    )
    {
        throw new NotImplementedException();
    }
}
