namespace GameStore.DTOS;

public record class FoglalasokDetailsDto(
     int Id,
     int Szoba_id,
     int Foglalo_id,
     DateTime Mikortol,
     DateTime Meddig
);
