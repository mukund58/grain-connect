using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using backend.Application.DTOs;
using backend.Application.Interfaces;
using backend.Domain.Common;
using Exceptions = backend.Application.Exceptions;

namespace backend.Api.Endpoints;

public static class AuthEndpoints
{
    public static RouteGroupBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth");

        group.MapPost("/register", Register)
            .WithName("Register")
            .WithSummary("User Registration")
            .WithDescription("Registers a new farmer user and returns access token.")
            .Produces<ApiResponse<AuthResponse>>(StatusCodes.Status200OK)
            .Produces<ApiResponse<object>>(StatusCodes.Status400BadRequest);

        group.MapPost("/login", Login)
            .WithName("Login")
            .WithSummary("User Login")
            .WithDescription("Authenticates user credentials and returns tokens.")
            .Produces<ApiResponse<AuthResponse>>(StatusCodes.Status200OK)
            .Produces<ApiResponse<object>>(StatusCodes.Status400BadRequest);

        group.MapPost("/refresh", Refresh)
            .WithName("RefreshToken")
            .WithSummary("Refresh Access Token")
            .WithDescription("Generates new access and refresh tokens using HTTP-only cookies.")
            .Produces<ApiResponse<AuthResponse>>(StatusCodes.Status200OK)
            .Produces<ApiResponse<object>>(StatusCodes.Status400BadRequest);

        group.MapPost("/logout", Logout)
            .WithName("Logout")
            .WithSummary("User Logout")
            .WithDescription("Clears tokens and logs the user out.")
            .RequireAuthorization()
            .Produces<ApiResponse>(StatusCodes.Status200OK)
            .Produces<ApiResponse<object>>(StatusCodes.Status401Unauthorized);

        group.MapGet("/me", Me)
            .WithName("GetCurrentUser")
            .WithSummary("Get Current User Details")
            .WithDescription("Returns active authenticated user information.")
            .RequireAuthorization()
            .Produces<ApiResponse<UserResponse>>(StatusCodes.Status200OK)
            .Produces<ApiResponse<object>>(StatusCodes.Status401Unauthorized);

        group.MapGet("/admin", AdminCheck)
            .WithName("AdminCheck")
            .WithSummary("Admin Check Endpoint")
            .WithDescription("Basic check to verify caller has administrative access.")
            .RequireAuthorization(policy => policy.RequireRole(Roles.Admin))
            .Produces<ApiResponse<string>>(StatusCodes.Status200OK)
            .Produces<ApiResponse<object>>(StatusCodes.Status403Forbidden);

        return group;
    }

    private static void SetTokenCookies(HttpContext context, string accessToken, string refreshToken)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddMinutes(15)
        };
        context.Response.Cookies.Append("accessToken", accessToken, cookieOptions);

        var refreshCookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(7)
        };
        context.Response.Cookies.Append("refreshToken", refreshToken, refreshCookieOptions);
    }

    private static async Task<Ok<ApiResponse<AuthResponse>>> Register(
        RegisterRequest request,
        IUserService userService,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        var result = await userService.RegisterAsync(request, cancellationToken);
        SetTokenCookies(context, result.AccessToken, result.RefreshToken);
        return TypedResults.Ok(ApiResponse<AuthResponse>.SuccessResult(result.Response, "Logged in successfully."));
    }

    private static async Task<Ok<ApiResponse<AuthResponse>>> Login(
        LoginRequest request,
        IUserService userService,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        var result = await userService.LoginAsync(request, cancellationToken);
        SetTokenCookies(context, result.AccessToken, result.RefreshToken);
        return TypedResults.Ok(ApiResponse<AuthResponse>.SuccessResult(result.Response, "Logged in successfully."));
    }

    private static async Task<Ok<ApiResponse<AuthResponse>>> Refresh(
        IUserService userService,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        var oldRefreshToken = context.Request.Cookies["refreshToken"];
        var result = await userService.RefreshAsync(oldRefreshToken, cancellationToken);
        SetTokenCookies(context, result.AccessToken, result.RefreshToken);
        return TypedResults.Ok(ApiResponse<AuthResponse>.SuccessResult(result.Response, "Token refreshed."));
    }

    private static async Task<Ok<ApiResponse>> Logout(
        IUserService userService,
        ClaimsPrincipal claimsPrincipal,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        if (Guid.TryParse(claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            await userService.LogoutAsync(userId, cancellationToken);
        }

        context.Response.Cookies.Delete("accessToken", new CookieOptions { HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict });
        context.Response.Cookies.Delete("refreshToken", new CookieOptions { HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict });

        return TypedResults.Ok(ApiResponse.SuccessResult("Logged out successfully."));
    }

    private static async Task<Ok<ApiResponse<UserResponse>>> Me(
        ClaimsPrincipal claimsPrincipal,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            throw new Exceptions.BadRequestException("Unauthorized");
        }

        var user = await userService.GetByIdAsync(userId, cancellationToken);
        return TypedResults.Ok(ApiResponse<UserResponse>.SuccessResult(user, "User details retrieved."));
    }

    private static Ok<ApiResponse<string>> AdminCheck()
    {
        return TypedResults.Ok(ApiResponse<string>.SuccessResult("Admin only", "Authorized successfully."));
    }
}
