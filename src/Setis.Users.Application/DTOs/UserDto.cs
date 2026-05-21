namespace Setis.Users.Application.DTOs;

public record UserDto(
    int Id,
    string Name,
    string Email,
    DateOnly BirthDate,
    DateOnly CreatedAt,
    DateOnly UpdatedAt);
