using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using backend.Application.DTOs;
using backend.Application.Interfaces;
using backend.Domain.Common;

namespace backend.Api.Endpoints;

public static class AdminEndpoints
{
    public static RouteGroupBuilder MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/admin")
            .RequireAuthorization(policy => policy.RequireRole(Roles.Admin));

        group.MapGet("/users", GetUsers)
            .WithName("GetUsers")
            .WithSummary("Get all users")
            .WithDescription("Returns all registered users.")
            .Produces<ApiResponse<List<UserResponse>>>(StatusCodes.Status200OK);

        group.MapGet("/categories", GetCategories)
            .WithName("GetCategories")
            .WithSummary("Get all categories")
            .WithDescription("Returns all active grain categories.")
            .Produces<ApiResponse<List<CategoryResponse>>>(StatusCodes.Status200OK);

        group.MapPost("/categories", CreateCategory)
            .WithName("CreateCategory")
            .WithSummary("Create Category")
            .WithDescription("Creates a new grain category.")
            .Produces<ApiResponse<CategoryResponse>>(StatusCodes.Status201Created)
            .Produces<ApiResponse<object>>(StatusCodes.Status400BadRequest);

        group.MapPut("/categories/{id:guid}", UpdateCategory)
            .WithName("UpdateCategory")
            .WithSummary("Update Category")
            .WithDescription("Updates an existing grain category details.")
            .Produces<ApiResponse<CategoryResponse>>(StatusCodes.Status200OK)
            .Produces<ApiResponse<object>>(StatusCodes.Status400BadRequest)
            .Produces<ApiResponse<object>>(StatusCodes.Status404NotFound);

        group.MapDelete("/categories/{id:guid}", DeleteCategory)
            .WithName("DeleteCategory")
            .WithSummary("Delete Category")
            .WithDescription("Soft deletes a grain category from the system.")
            .Produces<ApiResponse>(StatusCodes.Status204NoContent)
            .Produces<ApiResponse<object>>(StatusCodes.Status404NotFound);

        return group;
    }

    private static async Task<Ok<ApiResponse<List<UserResponse>>>> GetUsers(
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var result = await userService.GetAllAsync(cancellationToken);
        return TypedResults.Ok(ApiResponse<List<UserResponse>>.SuccessResult(result, "Users retrieved successfully."));
    }

    private static async Task<Ok<ApiResponse<List<CategoryResponse>>>> GetCategories(
        ICategoryService categoryService,
        CancellationToken cancellationToken)
    {
        var result = await categoryService.GetAllAsync(cancellationToken);
        return TypedResults.Ok(ApiResponse<List<CategoryResponse>>.SuccessResult(result, "Categories retrieved successfully."));
    }

    private static async Task<Created<ApiResponse<CategoryResponse>>> CreateCategory(
        CreateCategoryRequest request,
        ICategoryService categoryService,
        CancellationToken cancellationToken)
    {
        var result = await categoryService.CreateAsync(request, cancellationToken);
        return TypedResults.Created($"/admin/categories/{result.Id}", ApiResponse<CategoryResponse>.SuccessResult(result, "Category created successfully."));
    }

    private static async Task<Ok<ApiResponse<CategoryResponse>>> UpdateCategory(
        Guid id,
        UpdateCategoryRequest request,
        ICategoryService categoryService,
        CancellationToken cancellationToken)
    {
        var result = await categoryService.UpdateAsync(id, request, cancellationToken);
        return TypedResults.Ok(ApiResponse<CategoryResponse>.SuccessResult(result, "Category updated successfully."));
    }

    private static async Task<NoContent> DeleteCategory(
        Guid id,
        ICategoryService categoryService,
        CancellationToken cancellationToken)
    {
        await categoryService.DeleteAsync(id, cancellationToken);
        return TypedResults.NoContent();
    }
}
