using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Seedling.Data;
using Seedling.Dtos;
using Seedling.Models;

namespace Seedling.Endpoints
{
    public static class SeedlingEndpoints
    {
        public static async Task MapSeedlingEndpoint(this WebApplication app)
        {
            app.MapGet("/Seedlings", async (AppDbContext db) =>
            {
               
                return await db.Seedlings.ToListAsync();
            });

            app.MapGet("/Seedlings/{Id}", async(int Id, AppDbContext db) =>
            {
               var seedling = await db.Seedlings.FindAsync(Id);

               if(seedling==null)
                    return Results.NotFound();

               return Results.Ok(seedling);       
            });

            app.MapPost("/Seedlings", async(UpdateSeedlingRequest dto, AppDbContext db)=>
            {
                if(string.IsNullOrEmpty(dto.Name))
                        return Results.BadRequest("Nome é Obrigatório!");

                var seedling = new SeedlingRecord
                {
                    Name =dto.Name,
                    PlantingDay = dto.PlantingDay,
                    Price = dto.Price
                };
                db.Seedlings.Add(seedling);
                await db.SaveChangesAsync();
                
                return Results.Created($"/Seedlings/{seedling.Id}", seedling);
            });
            app.MapPut("/Seedlings/{Id}", async (int Id, UpdateSeedlingRequest dto, AppDbContext db)=>{
                
                var seedling = await db.Seedlings.FindAsync(Id);
                if(seedling == null)
                    return Results.NotFound();

                seedling.Name = dto.Name;
                seedling.PlantingDay = dto.PlantingDay;
                seedling.GerminationDay = dto.GerminationDay;
                seedling.Price = dto.Price;

                await db.SaveChangesAsync();
                
                return Results.Ok(seedling);
            });
            app.MapDelete("/Seedling/{Id}", async (int Id, AppDbContext db) =>
            {
                var seedling = await db.Seedlings.FindAsync(Id);
                if(seedling == null)
                    return Results.NotFound();

                db.Seedlings.Remove(seedling);
                await db.SaveChangesAsync();

                return Results.NoContent();
            });
        }
    }
}
