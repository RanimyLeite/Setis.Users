using Setis.Users.Application.DTOs;
using Setis.Users.Domain.Entities;

namespace Setis.Users.Application.Extensions;

/// <summary>
/// Extension methods para mapeamento entre entidades e DTOs.
/// </summary>
public static class UserMappingExtensions
{
    public static UserDto ToDto(this User user) =>
        new(user.Id, user.Name, user.Email, user.BirthDate, user.CreatedAt, user.UpdatedAt);

    public static IEnumerable<UserDto> ToDtoList(this IEnumerable<User> users) =>
        users.Select(u => u.ToDto());
}
