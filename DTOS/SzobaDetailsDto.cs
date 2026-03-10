namespace GameStore.DTOS;

public record class SzobaDetailsDto(
    int ID,
    int Sz_Szam,
    int Emelet,
    string Osztaly,
    int Ar);
