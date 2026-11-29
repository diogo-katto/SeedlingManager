using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Seedling.Data;
using Seedling.Dtos;
using Seedling.Validators;
using FluentValidation;
using Seedling.Models;


namespace Seedling.Endpoints
{
    public static class UserEndpoint
    {
        public static async Task MapUserEndpoint(this WebApplication app)
        {
            app.MapGet("/Seedling", async(AppDbContext db)=>
            {
                return await db.Users
                .Select(u => new Seedling.Dtos.UserResponse
                {
                    Username = u.Username,
                    Email = u.Email,
                    Id = u.Id
                })
                .ToListAsync();
            });
            app.MapGet("/Seedling/{Id}", async (AppDbContext db, int Id) =>
            {
                var user = await db.Users.FindAsync(Id);
                if(user == null)
                    return Results.NotFound();

                var response = new Seedling.Dtos.UserResponse
                {
                    Id = user.Id,
                    Email= user.Email,
                    Username= user.Username
                };
                return TypedResults.Ok(response); 
            });
            app.MapPost("/Seedling", async(AppDbContext db,Seedling.Dtos.RegisterRequest dto,UserValidator validators  ) =>
            {
                var result = await validators.ValidateAsync(dto);
                
                if (!result.IsValid)
                {
                    return Results.BadRequest(new { Errors = result.Errors });
                }
                var user = new User
                {
                    Username = dto.Username,
                    Email = dto.Email,
                    HarshPassword = dto.HarshPassword
                };
                db.Users.Add(user);
                await db.SaveChangesAsync();

                return Results.Created($"/Seedling/{user.Id}",user );
            });
            app.MapDelete("/Seedling/{Id}",async (AppDbContext db,int Id) =>
            {
                var user = await db.Users.FindAsync(Id);
                if (user == null)
                    return Results.NotFound();

                db.Users.Remove(user);
                await db.SaveChangesAsync();
                
                return Results.NoContent();     
            } );
            app.MapPut("/Seedling/{Id}", async(AppDbContext db, Seedling.Dtos.RegisterRequest dto, UserValidator validators, int Id) =>
            {
                var user = await db.Users.FindAsync(Id);
                if(user == null)
                    return Results.NotFound();
                user.Email = dto.Email;
                user.Username = dto.Username;
                user.HarshPassword = dto.HarshPassword;

                await db.SaveChangesAsync();
                
                var response = new UserResponse
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email
                };
                return Results.Ok(response);
            });
        }
    }
}