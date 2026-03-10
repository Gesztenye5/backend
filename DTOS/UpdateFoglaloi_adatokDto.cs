using System.ComponentModel.DataAnnotations;

namespace GameStore.DTOS;

public record class UpdateFoglaloi_adatokDto(      
      [Required]string Foglalo_neve,
      [Range(11,11)]decimal Telefonszam ,
      DateTime Szuletesi_datum 
);
