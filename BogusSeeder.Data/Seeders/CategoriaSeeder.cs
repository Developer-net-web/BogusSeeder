using Bogus;
using Bogus.DataSets;
using BogusSeeder.Data.DTOs;
using BogusSeeder.Data.Models;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BogusSeeder.Data.Seeders;

public class CategoriaSeeder
{
    private readonly CafeVirtualDbContext _dbContext;

    public CategoriaSeeder(CafeVirtualDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    //#region Variables

    private static readonly string[] Nombres =
    [
        "Cafés",
        "Tés e infusiones",
        "Bebidas frías",
        "Repostería",
        "Panadería",
        "Sándwiches",
        "Postres",
        "Snacks",
        "Accesorios",
        "Promociones"
    ];

    private static readonly HashSet<string> Locales =
    [
        "es_MX",
        "en"
    ];

    //#endregion

    //#region Métodos públicos

    public List<Categoria> Generar(int cantidad, string locale)
    {
        if (cantidad < 1 || cantidad > Nombres.Length)
            throw new ArgumentOutOfRangeException(nameof(cantidad), $"La cantidad debe estar entre 1 y {Nombres.Length}.");

        if (string.IsNullOrWhiteSpace(locale) || !Locales.Contains(locale))
            throw new ArgumentException("La configuración regional no es válida.", nameof(locale));

        var faker = new Faker(locale);

        return faker.PickRandom(Nombres, cantidad)
            .Select(nombre => new Categoria
            {
                Nombre = nombre,
                Descripcion = $"Productos relacionados con la categoría de {nombre.ToLower()}.",
                Activa = true
            })
            .ToList();
    }

    //#endregion

    #region Guardar

    public async Task<int> GuardarAsync(IEnumerable<CategoriaPreviewDto> categorias)
    {
        if (categorias == null)
            throw new ArgumentNullException(nameof(categorias));

        var lista = categorias.ToList();

        if (lista.Count == 0 || lista.Count > Nombres.Length)
            throw new ArgumentOutOfRangeException(nameof(categorias));

        if (lista.Any(c =>
            string.IsNullOrWhiteSpace(c.Nombre) ||
            c.Nombre.Length > 100 ||
            string.IsNullOrWhiteSpace(c.Descripcion) ||
            c.Descripcion.Length > 250))
        {
            throw new ArgumentException("Los datos de las categorías no son válidos.");
        }

        var nombres = lista
            .Select(c => c.Nombre.Trim())
            .ToList();

        if (nombres.Distinct(StringComparer.OrdinalIgnoreCase).Count() != nombres.Count)
            throw new InvalidOperationException("Existen categorías duplicadas en la solicitud.");

        var nombresExistentes = await _dbContext.Categorias
            .Where(c => nombres.Contains(c.Nombre))
            .Select(c => c.Nombre)
            .ToListAsync();

        if (nombresExistentes.Count > 0)
            throw new InvalidOperationException("Una o más categorías ya existen en la base de datos.");

        var nuevasCategorias = lista.Select(c => new Categoria
        {
            Nombre = c.Nombre.Trim(),
            Descripcion = c.Descripcion.Trim(),
            Activa = c.Activa
        }).ToList();

        _dbContext.Categorias.AddRange(nuevasCategorias);

        _dbContext.SeederEjecuciones.Add(new SeederEjecucione
        {
            TipoSeeder = "Categorias",
            RegistrosGenerados = nuevasCategorias.Count,
            FechaEjecucion = DateTime.Now
        });

        return await _dbContext.SaveChangesAsync();
    }

    #endregion
}
