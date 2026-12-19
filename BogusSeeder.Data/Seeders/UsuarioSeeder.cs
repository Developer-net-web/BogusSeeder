using Bogus;
using BogusSeeder.Data.DTOs;
using BogusSeeder.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BogusSeeder.Data.Seeders;

public class UsuarioSeeder
{
    private readonly CafeVirtualDbContext _dbContext;

    public UsuarioSeeder(CafeVirtualDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    #region Configuración

    private static readonly HashSet<string> Locales =
    [
        "es_MX",
        "es",
        "en",
        "pt_BR",
        "fr"
    ];

    private static readonly int[] Antiguedades = [1, 2, 5, 10];

    private static readonly HashSet<string> Estados =
    [
        "aleatorio",
        "activos",
        "inactivos"
    ];

    #endregion

    #region Generar

    public List<Usuario> Generar(int cantidad, string locale, int antiguedad, string estado)
    {
        ValidarParametros(cantidad, locale, antiguedad, estado);

        var faker = new Faker<Usuario>(locale)
            .RuleFor(u => u.Nombre, f => f.Name.FullName())
            .RuleFor(u => u.Email, f => f.Internet.Email())
            .RuleFor(u => u.FechaRegistro, f =>
                f.Date.Past(antiguedad))
            .RuleFor(u => u.Activo, f => estado switch
            {
                "activos" => true,
                "inactivos" => false,
                "aleatorio" => f.Random.Bool(),
                _ => false
            });

        return faker.Generate(cantidad);
    }

    #endregion

    #region Guardar

    public async Task<int> GuardarAsync(IEnumerable<UsuarioPreviewDto> usuarios)
    {
        var nuevosUsuarios = usuarios.Select(u => new Usuario
        {
            Nombre = u.Nombre,
            Email = u.Email,
            FechaRegistro = u.FechaRegistro,
            Activo = u.Activo
        }).ToList();

        _dbContext.Usuarios.AddRange(nuevosUsuarios);

        _dbContext.SeederEjecuciones.Add(new SeederEjecucione
        {
            TipoSeeder = "Usuario",
            RegistrosGenerados = nuevosUsuarios.Count,
            FechaEjecucion = DateTime.Now
        });

        return await _dbContext.SaveChangesAsync();
    }

    #endregion

    #region Validaciones

    private static void ValidarParametros(int cantidad, string locale, int antiguedad, string estado)
    {
        if (cantidad < 1 || cantidad > 10000)
            throw new ArgumentOutOfRangeException(nameof(cantidad));

        if (string.IsNullOrWhiteSpace(locale) || !Locales.Contains(locale))
            throw new ArgumentException("La configuración regional no es válida.");

        if (!Antiguedades.Contains(antiguedad))
            throw new ArgumentOutOfRangeException(nameof(antiguedad));

        if (string.IsNullOrWhiteSpace(estado) || !Estados.Contains(estado))
            throw new ArgumentException("El estado seleccionado no es válido.");
    }

    #endregion
}