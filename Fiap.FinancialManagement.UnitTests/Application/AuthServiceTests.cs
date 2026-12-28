using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Exceptions;
using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Application.Services;
using Fiap.FinancialManagement.Application.Validators;
using Fiap.FinancialManagement.Domain.Entities;
using Fiap.FinancialManagement.Infrastructure.Security;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Fiap.FinancialManagement.UnitTests.Application;

public class AuthServiceTests
{
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly ITokenService _tokenService = Substitute.For<ITokenService>();
    private readonly PasswordService _passwordService = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _service = new AuthService(
            _userRepository,
            Substitute.For<IUnitOfWork>(),
            _passwordService,
            _tokenService,
            new RegisterUserRequestValidator(),
            new LoginRequestValidator(),
            NullLogger<AuthService>.Instance);
    }

    [Fact]
    public async Task RegisterAsync_StoresPasswordHash()
    {
        User? saved = null;
        _userRepository.Add(Arg.Do<User>(user => saved = user));

        await _service.RegisterAsync(
            new RegisterUserRequest("Mary", "MARY@example.com", "Password123"), TestContext.Current.CancellationToken);

        Assert.NotNull(saved);
        Assert.Equal("mary@example.com", saved.Email);
        Assert.NotEqual("Password123", saved.PasswordHash);
        Assert.True(_passwordService.Verify(saved, "Password123"));
    }

    [Fact]
    public async Task RegisterAsync_RejectsDuplicatedEmail()
    {
        SetExistingUser();

        await Assert.ThrowsAsync<ConflictException>(() => _service.RegisterAsync(
            new RegisterUserRequest("Mary", "mary@example.com", "Password123"), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task LoginAsync_RejectsWrongPassword()
    {
        SetExistingUser();

        await Assert.ThrowsAsync<UnauthorizedException>(() => _service.LoginAsync(
            new LoginRequest("mary@example.com", "Wrong123"), TestContext.Current.CancellationToken));

        _tokenService.DidNotReceiveWithAnyArgs().CreateToken(null!);
    }

    private void SetExistingUser()
    {
        var user = new User("Mary", "mary@example.com");
        user.SetPasswordHash(_passwordService.Hash(user, "Password123"));
        _userRepository.GetByEmailAsync("mary@example.com", Arg.Any<CancellationToken>()).Returns(user);
    }
}
