using System;

namespace backend.Application.DTOs;

public record CategoryResponse(
    Guid Id,
    string Name,
    string Description,
    DateTime CreatedAt
);

public record CreateCategoryRequest(
    string Name,
    string Description
);

public record UpdateCategoryRequest(
    string Name,
    string Description
);
