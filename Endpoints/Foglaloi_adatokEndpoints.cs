using GameStore.Data;
using GameStore.DTOS;
using GameStore.Entities;
using GameStore.Mapping;
using Microsoft.EntityFrameworkCore;


namespace GameStore.Endpoints;

public static class Foglaloi_adatokEndpoints
{
const string GetFoglaloi_adatokEndpointName = "GetFoglaloi_adatok"; 
    public static RouteGroupBuilder MapFoglaloi_adatokEndpoints(this WebApplication app)
    {
        //Get /foglaloi_adatok
        var group = app.MapGroup("foglaloi_adatok").WithParameterValidation();

       
          
        // Get /foglaloi_adatok/1
        group.MapGet("/{id}", async (int id, BalneoContext dbContext) =>
        {
            Foglaloi_adatok? foglaloi_adatok = await dbContext.Foglaloi_adatok.FindAsync(id);

            return foglaloi_adatok is null ? Results.NotFound() : Results.Ok(foglaloi_adatok.ToFoglaloi_adatokDetailsDto());
        });

        //Post /foglaloi_adatok
        group.MapPost("/", async (CreateFoglaloi_adatokDto newFoglaloi_adatok, BalneoContext dbContext) =>
        {
        Foglaloi_adatok foglaloi_adatok = newFoglaloi_adatok.ToEntity();
           
        dbContext.Foglaloi_adatok.Add(foglaloi_adatok);
        await dbContext.SaveChangesAsync();
            
        return Results.CreatedAtRoute(GetFoglaloi_adatokEndpointName, new { id = foglaloi_adatok.ID }, foglaloi_adatok.ToFoglaloi_adatokDetailsDto());
        });

        // Put /foglaloi_adatok/1
        group.MapPut("/{id}", async (int id, UpdateFoglaloi_adatokDto updatedFoglaloi_adatok, BalneoContext dbContex) =>
        {
            var existingGame = await dbContex.Foglaloi_adatok.FindAsync(id);
            if (existingGame is null)
            {
                return Results.NotFound();
            }

            dbContex.Entry(existingGame).CurrentValues.SetValues(updatedFoglaloi_adatok.ToEntity(id));
            await dbContex.SaveChangesAsync();
            return Results.NoContent();
        });

        // Delete /foglaloi_adatok/1

        group.MapDelete("/{id}", async (int id, BalneoContext dbContex) =>
        {
           await dbContex.Foglaloi_adatok.Where(foglaloi_adatok => foglaloi_adatok.ID == id).ExecuteDeleteAsync();
            return Results.NoContent();
        });

        return group;
    }
}
