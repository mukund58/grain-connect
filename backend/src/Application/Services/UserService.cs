using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using backend.Application.DTOs;
using backend.Application.Exceptions;
using backend.Application.Interfaces;
using backend.Application.Mappings;
using backend.Domain.Entities;
using backend.Domain.Enums;

namespace backend.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IAppDbContext _dbContext;
    private readonly IJwtService _jwtService;
    private readonly IActivityLogService _activityLogService;
    private readonly IValidator<RegisterRequest> _registerValidator;
    private readonly IValidator<LoginRequest> _loginValidator;

    public UserService(
        IUserRepository userRepository,
        IAppDbContext dbContext,
        IJwtService jwtService,
        IActivityLogService activityLogService,
        IValidator<RegisterRequest> registerValidator,
        IValidator<LoginRequest> loginValidator)
    {
        _userRepository = userRepository;
        _dbContext = dbContext;
        _jwtService = jwtService;
        _activityLogService = activityLogService;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
    }

    public async Task<UserAuthResult> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var validationResult = await _registerValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            throw new Exceptions.ValidationException(errors);
        }

        var exists = await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken);
        if (exists)
            throw new BadRequestException("Email already exists");

        using var transaction = await _dbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                Role = UserRole.Farmer, // Default role
                PasswordHash = PasswordService.Hash(request.Password)
            };

            var token = _jwtService.GenerateToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            _userRepository.Add(user);
            await _dbContext.SaveChangesAsync(cancellationToken);

            await _activityLogService.LogAsync("User Registered", $"User '{user.Email}' registered successfully.", user.Id.ToString(), cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            var authResponse = new AuthResponse(string.Empty, user.Name, user.Email, user.Role.ToString());
            return new UserAuthResult(authResponse, token, refreshToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<UserAuthResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var validationResult = await _loginValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            throw new Exceptions.ValidationException(errors);
        }

        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user == null || !PasswordService.Verify(request.Password, user.PasswordHash))
            throw new BadRequestException("Invalid email or password");

        using var transaction = await _dbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            var token = _jwtService.GenerateToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            _userRepository.Update(user);
            await _dbContext.SaveChangesAsync(cancellationToken);

            await _activityLogService.LogAsync("User Logged In", $"User '{user.Email}' logged in successfully.", user.Id.ToString(), cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            var authResponse = new AuthResponse(string.Empty, user.Name, user.Email, user.Role.ToString());
            return new UserAuthResult(authResponse, token, refreshToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<UserAuthResult> RefreshAsync(string? refreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(refreshToken))
            throw new BadRequestException("Refresh token is missing.");

        var user = await _userRepository.GetByRefreshTokenAsync(refreshToken, cancellationToken);
        if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            throw new BadRequestException("Invalid/expired refresh token.");

        using var transaction = await _dbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            var newToken = _jwtService.GenerateToken(user);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            _userRepository.Update(user);
            await _dbContext.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            var authResponse = new AuthResponse(string.Empty, user.Name, user.Email, user.Role.ToString());
            return new UserAuthResult(authResponse, newToken, newRefreshToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task LogoutAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
            return; // Ignore if user doesn't exist

        using var transaction = await _dbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;

            _userRepository.Update(user);
            await _dbContext.SaveChangesAsync(cancellationToken);

            await _activityLogService.LogAsync("User Logged Out", $"User '{user.Email}' logged out.", user.Id.ToString(), cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<UserResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user == null)
            throw new NotFoundException("User not found.");

        return user.ToResponse();
    }

    public async Task<List<UserResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        return users.Select(u => u.ToResponse()).ToList();
    }
}
