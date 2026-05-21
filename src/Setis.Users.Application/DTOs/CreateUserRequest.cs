namespace Setis.Users.Application.DTOs;

public record CreateUserRequest(string Name, string Email, DateOnly BirthDate);
