namespace GameStore.DTOS;

public record class CreateFoglalasokDto
(
     int Szoba_id,
     int Foglalo_id,
     DateTime Mikortol,
     DateTime Meddig
);
