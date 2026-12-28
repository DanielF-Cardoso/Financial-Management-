namespace Fiap.FinancialManagement.Application.DTOs;

public record RegisterUserRequest(string Name, string Email, string Password);

public record LoginRequest(string Email, string Password);

public record TokenResponse(string AccessToken, string TokenType, DateTime ExpiresAt);

public record UserResponse(Guid UserId, string Name, string Email, string Role, DateTime CreatedAt);
