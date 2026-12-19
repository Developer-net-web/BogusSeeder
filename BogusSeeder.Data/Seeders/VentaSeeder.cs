using Bogus;
using BogusSeeder.Data.DTOs;
using BogusSeeder.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BogusSeeder.Data.Seeders;
public class VentaSeeder
{
    private readonly CafeVirtualDbContext _dbContext;

    public VentaSeeder(CafeVirtualDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<Venta> Generar(int cantidad, IEnumerable<int> usuarioIds, IEnumerable<Producto> productos, DateTime fechaDesde, DateTime fechaHasta)
    {
        if (cantidad < 1 || cantidad > 10000)
            throw new ArgumentOutOfRangeException(nameof(cantidad));

        if (fechaDesde > fechaHasta)
            throw new ArgumentException("La fecha inicial no puede ser mayor que la fecha final.");

        var usuarios = usuarioIds
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        var productosDisponibles = productos
            .Where(p => p.Id > 0 && p.Activo && p.Precio > 0)
            .GroupBy(p => p.Id)
            .Select(g => g.First())
            .ToList();

        if (usuarios.Count == 0)
            throw new InvalidOperationException("No existen usuarios disponibles para generar ventas.");

        if (productosDisponibles.Count == 0)
            throw new InvalidOperationException("No existen productos disponibles para generar ventas.");

        var preciosProductos = productosDisponibles.ToDictionary(
            p => p.Id,
            p => p.Precio);

        var productosIds = preciosProductos.Keys.ToList();

        var faker = new Faker<Venta>("es_MX")
            .RuleFor(v => v.UsuarioId, f => f.PickRandom(usuarios))
            .RuleFor(v => v.ProductoId, f => f.PickRandom(productosIds))
            .RuleFor(v => v.Cantidad, f => f.Random.Int(1, 10))
            .RuleFor(v => v.PrecioUnitario, (f, v) =>
                preciosProductos[v.ProductoId])
            .RuleFor(v => v.FechaVenta, f =>
                f.Date.Between(fechaDesde, fechaHasta));

        return faker.Generate(cantidad);
    }

    #region Guardar

    public async Task<int> GuardarAsync(IEnumerable<VentaPreviewDto> ventas)
    {
        if (ventas == null)
            throw new ArgumentNullException(nameof(ventas));

        var lista = ventas.ToList();

        if (lista.Count == 0 || lista.Count > 10000)
            throw new ArgumentOutOfRangeException(
                nameof(ventas),
                "La cantidad de ventas debe estar entre 1 y 10000.");

        if (lista.Any(v =>
            v == null ||
            v.UsuarioId <= 0 ||
            v.ProductoId <= 0 ||
            v.Cantidad < 1 ||
            v.PrecioUnitario <= 0 ||
            v.PrecioUnitario > 99999999.99m ||
            decimal.Round(v.PrecioUnitario, 2) != v.PrecioUnitario))
        {
            throw new ArgumentException(
                "Uno o más registros contienen datos inválidos.",
                nameof(ventas));
        }

        var usuarioIds = lista
            .Select(v => v.UsuarioId)
            .Distinct()
            .ToList();

        var productoIds = lista
            .Select(v => v.ProductoId)
            .Distinct()
            .ToList();

        var usuariosExistentes = await _dbContext.Usuarios
            .Where(u => usuarioIds.Contains(u.Id) && u.Activo)
            .Select(u => u.Id)
            .ToListAsync();

        if (usuariosExistentes.Count != usuarioIds.Count)
            throw new InvalidOperationException(
                "Uno o más usuarios no existen o están inactivos.");

        var productosExistentes = await _dbContext.Productos
            .Where(p => productoIds.Contains(p.Id) && p.Activo && p.Precio > 0)
            .Select(p => p.Id)
            .ToListAsync();

        if (productosExistentes.Count != productoIds.Count)
            throw new InvalidOperationException(
                "Uno o más productos no existen o están inactivos.");

        var nuevasVentas = lista.Select(v => new Venta
        {
            UsuarioId = v.UsuarioId,
            ProductoId = v.ProductoId,
            Cantidad = v.Cantidad,
            PrecioUnitario = v.PrecioUnitario,
            FechaVenta = v.FechaVenta
        }).ToList();

        _dbContext.Ventas.AddRange(nuevasVentas);

        _dbContext.SeederEjecuciones.Add(new SeederEjecucione
        {
            TipoSeeder = "Ventas",
            RegistrosGenerados = nuevasVentas.Count,
            FechaEjecucion = DateTime.Now
        });

        return await _dbContext.SaveChangesAsync();
    }

    #endregion
}
