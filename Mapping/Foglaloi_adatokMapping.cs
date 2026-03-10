using GameStore.Entities;
using GameStore.DTOS;

namespace GameStore.Mapping;

public static class Foglaloi_adatokMapping
{
     public static Foglaloi_adatok ToEntity(this CreateFoglaloi_adatokDto foglaloi_adatok)
    {
        return new Foglaloi_adatok()
        {
            Foglalo_neve = foglaloi_adatok.Foglalo_neve,
            Telefonszam = foglaloi_adatok.Telefonszam,
            Szuletesi_datum = foglaloi_adatok.Szuletesi_datum
        };
    }   

     public static Foglaloi_adatok ToEntity(this UpdateFoglaloi_adatokDto foglaloi_adatok, int id)
    {
        return new Foglaloi_adatok()
        {   
            ID = id,
            Foglalo_neve = foglaloi_adatok.Foglalo_neve,
            Telefonszam = foglaloi_adatok.Telefonszam,
            Szuletesi_datum = foglaloi_adatok.Szuletesi_datum
        };
    } 
  

     public static Foglaloi_adatokDetailsDto ToFoglaloi_adatokDetailsDto(this Foglaloi_adatok foglaloi_adatok)
    {
        return  new(
                foglaloi_adatok.ID,
                foglaloi_adatok.Foglalo_neve,
                foglaloi_adatok.Telefonszam,
                foglaloi_adatok.Szuletesi_datum
            );
    }
}
