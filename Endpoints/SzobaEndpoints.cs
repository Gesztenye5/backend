using GameStore.Data;
using GameStore.DTOS;
using GameStore.Entities;
using GameStore.Mapping;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Endpoints;

public static class SzobaEndpoints
{
const string GetSzobaEndpointName = "GetSzoba"; 
    public static RouteGroupBuilder MapSzobaEndpoints(this WebApplication app)
    {
        //Get /szoba
        var group = app.MapGroup("szoba").WithParameterValidation();
        
          
        // Get /szoba/1
        group.MapGet("/{id}", async (int id, BalneoContext dbContext) =>
        {
            Szoba? szoba = await dbContext.Szoba.FindAsync(id);

            return szoba is null ? Results.NotFound() : Results.Ok(szoba.ToSzobaDetailsDto());
        });

        // Delete /szoba/1

        group.MapDelete("/{id}", async (int id, BalneoContext dbContex) =>
        {
           await dbContex.Szoba.Where(szoba => szoba.ID == id).ExecuteDeleteAsync();
            return Results.NoContent();
        });

        return group;
    }
}
