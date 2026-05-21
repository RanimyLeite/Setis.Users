namespace Setis.Users.Application.DTOs;

public record UpdateUserRequest(string Name, string Email, DateOnly BirthDate);
