using System;

namespace GameStore.Entities;

public class Foglalasok
{
public int Id { get; set; }
public int Szoba_id { get; set; }
public int Foglalo_id { get; set; }
public DateTime Mikortol { get; set; }
public DateTime Meddig { get; set; }
}
