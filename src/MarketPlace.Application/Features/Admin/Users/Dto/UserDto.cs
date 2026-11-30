namespace MarketPlace.Application.Features.Admin.Users.Dto;

public record class UserDto
(
  Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Role
   
);
