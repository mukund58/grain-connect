using System;
using backend.Domain.Enums;

namespace backend.Application.DTOs;

public record UserResponse(
    Guid Id,
    string Name,
    string Email,
    UserRole Role,
    string? ProfileImagePath,
    DateTime CreatedAt
);

public record CreateUserRequestDto(
    string Name,
    string Email,
    string Password,
    UserRole Role
);
