using System;
using System.Collections.Generic;

namespace BogusSeeder.Data.Models;

public partial class SeederEjecucione
{
    public int Id { get; set; }

    public string TipoSeeder { get; set; } = null!;

    public int RegistrosGenerados { get; set; }

    public DateTime FechaEjecucion { get; set; }
}
