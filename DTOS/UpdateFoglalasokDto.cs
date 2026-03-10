using System.ComponentModel.DataAnnotations;

namespace GameStore.DTOS;

public record class UpdateFoglalasokDto(
     int Szoba_id,
     int Foglalo_id,
     DateTime Mikortol,
     DateTime Meddig
);



