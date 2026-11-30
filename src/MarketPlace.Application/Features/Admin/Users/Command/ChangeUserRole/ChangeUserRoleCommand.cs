using MarketPlace.Domain.Common.ResultPattern;
using MediatR;

namespace MarketPlace.Application.Features.Admin.Users.Command.ChangeUserRole;

public record class ChangeUserRoleCommand(Guid UserId, string Role) : IRequest<Result>;
