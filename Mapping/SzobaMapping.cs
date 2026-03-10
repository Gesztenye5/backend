using GameStore.Entities;
using GameStore.DTOS;
namespace GameStore.Mapping;

public static class SzobaMapping
{
   public static SzobaDetailsDto ToSzobaDetailsDto(this Szoba szoba)
    {
        return  new(
                szoba.ID,
                szoba.Sz_Szam,
                szoba.Emelet,
                szoba.Osztaly,
                szoba.Ar
            );
    }
}
