using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Seedling.Dtos;
using Seedling.Services.Interfaces;

namespace Seedling.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoint(this WebApplication app)
    {
        app.MapPost("/auth/login", async Task<Results<Ok<LoginResponse>, UnauthorizedHttpResult>>
            (LoginRequest request, IAuthService authService) =>
        {
            var result = await authService.LoginAsync(request);

            if (result is null)
            {
                return TypedResults.Unauthorized();
            }

            return TypedResults.Ok(result);
        });
    }
}