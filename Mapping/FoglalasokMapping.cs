using GameStore.Entities;
using GameStore.DTOS;

namespace GameStore.Mapping;

public static class FoglalasokMapping
{
     public static Foglalasok ToEntity(this CreateFoglalasokDto foglalasok)
    {
        return new Foglalasok()
        {
            Szoba_id = foglalasok.Szoba_id,
            Foglalo_id = foglalasok.Foglalo_id,
            Mikortol = foglalasok.Mikortol,
            Meddig = foglalasok.Meddig
        };
    }   

     public static Foglalasok ToEntity(this UpdateFoglalasokDto foglalasok, int id)
    {
        return new Foglalasok()
        {   
            Id = id,
            Szoba_id = foglalasok.Szoba_id,
            Foglalo_id = foglalasok.Foglalo_id,
            Mikortol = foglalasok.Mikortol,
            Meddig = foglalasok.Meddig
        };
    } 
  

     public static FoglalasokDetailsDto ToFoglalasokDetailsDto(this Foglalasok foglalasok)
    {
        return  new(
                foglalasok.Id,
                foglalasok.Szoba_id,
                foglalasok.Foglalo_id,
                foglalasok.Mikortol,
                foglalasok.Meddig
            );
    }
}
