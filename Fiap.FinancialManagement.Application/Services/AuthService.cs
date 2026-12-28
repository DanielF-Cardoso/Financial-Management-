using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Exceptions;
using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Application.Mappings;
using Fiap.FinancialManagement.Domain.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Fiap.FinancialManagement.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;
    private readonly IValidator<RegisterUserRequest> _registerValidator;
    private readonly IValidator<LoginRequest> _loginValidator;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IPasswordService passwordService,
        ITokenService tokenService,
        IValidator<RegisterUserRequest> registerValidator,
        IValidator<LoginRequest> loginValidator,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _passwordService = passwordService;
        _tokenService = tokenService;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
        _logger = logger;
    }

    public async Task<UserResponse> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken = default)
    {
        await _registerValidator.ValidateAndThrowAsync(request, cancellationToken);

        var email = User.NormalizeEmail(request.Email);

        if (await _userRepository.GetByEmailAsync(email, cancellationToken) is not null)
        {
            throw new ConflictException("Email is already registered.");
        }

        var user = new User(request.Name, email);
        user.SetPasswordHash(_passwordService.Hash(user, request.Password));

        _userRepository.Add(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {UserId} registered", user.UserId);

        return user.ToResponse();
    }

    public async Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        await _loginValidator.ValidateAndThrowAsync(request, cancellationToken);

        var user = await _userRepository.GetByEmailAsync(User.NormalizeEmail(request.Email), cancellationToken);

        if (user is null || !_passwordService.Verify(user, request.Password))
        {
            _logger.LogWarning("Login attempt rejected");
            throw new UnauthorizedException("Invalid email or password.");
        }

        _logger.LogInformation("User {UserId} logged in", user.UserId);

        return _tokenService.CreateToken(user);
    }
}
