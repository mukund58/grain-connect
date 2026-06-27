using backend.Application.DTOs;
using backend.Domain.Entities;

namespace backend.Application.Mappings;

public static class MappingExtensions
{
    public static CategoryResponse ToResponse(this Category category)
    {
        return new CategoryResponse(
            category.Id,
            category.Name,
            category.Description,
            category.CreatedAt
        );
    }

    public static UserResponse ToResponse(this User user)
    {
        return new UserResponse(
            user.Id,
            user.Name,
            user.Email,
            user.Role,
            user.ProfileImagePath,
            user.CreatedAt
        );
    }
}
