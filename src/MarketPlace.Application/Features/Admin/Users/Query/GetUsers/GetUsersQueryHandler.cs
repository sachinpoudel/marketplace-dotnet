using System;
using MarketPlace.Application.Common.Interfaces.Admin;
using MarketPlace.Application.Common.Models;
using MarketPlace.Application.Features.Admin.Users.Command;
using MarketPlace.Application.Features.Admin.Users.Dto;
using MediatR;

namespace MarketPlace.Application.Features.Admin.Users.Query.GetUsers;

public class GetUsersQueryHandler(IUserAdministrationService userAdministrationService) : IRequestHandler<UserQuery, PaginatedList<UserDto>>
{
    public async Task<PaginatedList<UserDto>> Handle(UserQuery request, CancellationToken cancellationToken)
    {
        var result = await userAdministrationService.GetUsersAsync(request, cancellationToken);
        return result.Value;
    }
}
