using GameStore.Data;
using GameStore.DTOS;
using GameStore.Entities;
using GameStore.Mapping;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Endpoints;

public static class FoglalasokEndpoints
{
    const string GetFoglalasokEndpointName = "GetFoglalasok"; 
    public static RouteGroupBuilder MapFoglalasokEndpoints(this WebApplication app)
    {
        //Get /foglalasok
        var group = app.MapGroup("foglalasok").WithParameterValidation();

      
        // Get /foglalasok/1
        group.MapGet("/{id}", async (int id, BalneoContext dbContext) =>
        {
            Foglalasok? foglalas = await dbContext.Foglalasok.FindAsync(id);

            return foglalas is null ? Results.NotFound() : Results.Ok(foglalas.ToFoglalasokDetailsDto());
        });

        //Post /foglalasok
        group.MapPost("/", async (CreateFoglalasokDto newFoglalas, BalneoContext dbContext) =>
        {
        Foglalasok foglalas = newFoglalas.ToEntity();
           
        dbContext.Foglalasok.Add(foglalas);
        await dbContext.SaveChangesAsync();
            
        return Results.CreatedAtRoute(GetFoglalasokEndpointName, new { id = foglalas.Id }, foglalas.ToFoglalasokDetailsDto());
        });

        // Put /foglalasok/1
        group.MapPut("/{id}", async (int id, UpdateFoglalasokDto updatedFoglalas, BalneoContext dbContex) =>
        {
            var existingGame = await dbContex.Foglalasok.FindAsync(id);
            if (existingGame is null)
            {
                return Results.NotFound();
            }

            dbContex.Entry(existingGame).CurrentValues.SetValues(updatedFoglalas.ToEntity(id));
            await dbContex.SaveChangesAsync();
            return Results.NoContent();
        });

        // Delete /foglalasok/1

        group.MapDelete("/{id}", async (int id, BalneoContext dbContex) =>
        {
           await dbContex.Foglalasok.Where(foglalas => foglalas.Id == id).ExecuteDeleteAsync();
            return Results.NoContent();
        });

        return group;
    }
}
