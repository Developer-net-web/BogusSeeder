using System;
using System.Collections.Generic;

namespace BogusSeeder.Data.Models;

public partial class ProductosAuditorium
{
    public int IdAuditoria { get; set; }

    public int IdProducto { get; set; }

    public string? NombreAnterior { get; set; }

    public decimal? PrecioAnterior { get; set; }

    public int? StockAnterior { get; set; }

    public string? NombreNuevo { get; set; }

    public decimal? PrecioNuevo { get; set; }

    public int? StockNuevo { get; set; }

    public DateTime FechaCambio { get; set; }
}
