using BogusSeeder.Data.DTOs;
using BogusSeeder.Data.Models;
using BogusSeeder.Data.Seeders;
using BogusSeeder.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace BogusSeeder.Controllers;

public class HomeController : Controller
{
    #region Variables

    private readonly ILogger<HomeController> _logger;
    private readonly CafeVirtualDbContext _dbContext;

    private readonly UsuarioSeeder _usuarioSeeder;
    private readonly ProductoSeeder _productoSeeder;
    private readonly CategoriaSeeder _categoriaSeeder;
    private readonly VentaSeeder _ventaSeeder;

    #endregion

    #region Constructor

    public HomeController(ILogger<HomeController> logger, CafeVirtualDbContext context, UsuarioSeeder usuarioSeeder, ProductoSeeder productoSeeder, CategoriaSeeder categoriaSeeder, VentaSeeder ventaSeeder)
    {
        _logger = logger;
        _dbContext = context;
        _usuarioSeeder = usuarioSeeder;
        _productoSeeder = productoSeeder;
        _categoriaSeeder = categoriaSeeder;
        _ventaSeeder = ventaSeeder;
    }

    #endregion

    #region Vistas

    public IActionResult Index() => View();

    public IActionResult Usuarios() => View();

    public IActionResult Productos() => View();

    public IActionResult Categorias() => View();

    public IActionResult Ventas() => View();

    public IActionResult Privacy() => View();

    #endregion

    #region Usuarios

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult VistaPreviaUsuarios(int cantidad, string locale, int antiguedad, string estado)
    {
        try
        {
            var usuarios = _usuarioSeeder.Generar(cantidad, locale, antiguedad, estado);

            return Json(new
            {
                success = true,
                data = usuarios
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar vista previa de usuarios.");

            return StatusCode(500, new
            {
                success = false,
                message = "No fue posible generar la vista previa de usuarios."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerarUsuarios([FromBody] List<UsuarioPreviewDto> usuarios)
    {
        try
        {
            if (usuarios == null || usuarios.Count == 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "No existen usuarios para insertar."
                });
            }

            var total = await _usuarioSeeder.GuardarAsync(usuarios);

            return Json(new
            {
                success = true,
                message = $"{total} usuarios insertados correctamente.",
                total
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al insertar usuarios.");

            return StatusCode(500, new
            {
                success = false,
                message = "No fue posible insertar los usuarios."
            });
        }
    }

    #endregion

    #region Categorías

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult VistaPreviaCategorias(int cantidad, string locale)
    {
        try
        {
            var categorias = _categoriaSeeder.Generar(cantidad, locale);

            return Json(new
            {
                success = true,
                data = categorias
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar vista previa de categorías.");

            return StatusCode(500, new
            {
                success = false,
                message = "No fue posible generar la vista previa de categorías."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerarCategorias([FromBody] List<CategoriaPreviewDto> categoriasDto)
    {
        try
        {
            if (categoriasDto == null || categoriasDto.Count == 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "No existen categorías para insertar."
                });
            }

            var total = await _categoriaSeeder.GuardarAsync(categoriasDto);

            return Json(new
            {
                success = true,
                message = $"{total} categorías insertadas correctamente.",
                total
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error de base de datos al insertar categorías.");

            return StatusCode(500, new
            {
                success = false,
                message = "No fue posible guardar las categorías en la base de datos."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado al insertar categorías.");

            return StatusCode(500, new
            {
                success = false,
                message = "Ocurrió un error al insertar las categorías."
            });
        }
    }

    #endregion

    #region Productos

    [HttpGet]
    public async Task<IActionResult> ObtenerCategorias()
    {
        try
        {
            var categorias = await _dbContext.Categorias
                .AsNoTracking()
                .Where(c => c.Activa)
                .OrderBy(c => c.Nombre)
                .Select(c => new
                {
                    id = c.Id,
                    nombre = c.Nombre
                })
                .ToListAsync();

            return Json(categorias);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener categorías.");

            return StatusCode(500, new
            {
                success = false,
                message = "No fue posible obtener las categorías."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VistaPreviaProductos(int cantidad, int? categoriaId, decimal precioMinimo, decimal precioMaximo)
    {
        try
        {
            ValidarPrecios(precioMinimo, precioMaximo);

            var categoriaIds = await ObtenerIdsCategorias(categoriaId);

            var productos = _productoSeeder.Generar(cantidad, categoriaIds, precioMinimo, precioMaximo);

            return Json(new
            {
                success = true,
                data = productos
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar vista previa de productos.");

            return StatusCode(500, new
            {
                success = false,
                message = "No fue posible generar la vista previa de productos."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerarProductos([FromBody] List<ProductoPreviewDto> productosDto)
    {
        try
        {
            if (productosDto == null || productosDto.Count == 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "No existen productos para insertar."
                });
            }

            var total = await _productoSeeder.GuardarAsync(productosDto);

            return Json(new
            {
                success = true,
                message = $"{total} productos insertados correctamente.",
                total
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error de base de datos al insertar productos.");

            return StatusCode(500, new
            {
                success = false,
                message = "No fue posible guardar los productos en la base de datos."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado al insertar productos.");

            return StatusCode(500, new
            {
                success = false,
                message = "Ocurrió un error al insertar los productos."
            });
        }
    }

    private async Task<List<int>> ObtenerIdsCategorias(int? categoriaId)
    {
        var consulta = _dbContext.Categorias
            .AsNoTracking()
            .Where(c => c.Activa);

        if (categoriaId.HasValue)
        {
            consulta = consulta.Where(c => c.Id == categoriaId.Value);
        }

        var categoriaIds = await consulta
            .Select(c => c.Id)
            .ToListAsync();

        if (categoriaIds.Count == 0)
        {
            var mensaje = categoriaId.HasValue
                ? "La categoría seleccionada no existe o está inactiva."
                : "No existen categorías activas disponibles.";

            throw new InvalidOperationException(mensaje);
        }

        return categoriaIds;
    }

    #endregion

    #region Ventas

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VistaPreviaVentas(int cantidad, DateTime fechaDesde, DateTime fechaHasta)
    {
        try
        {
            ValidarCantidad(cantidad);
            ValidarFechas(fechaDesde, fechaHasta);

            var (usuarioIds, productos) = await ObtenerDatosParaVentas();

            var ventas = _ventaSeeder.Generar(
                cantidad,
                usuarioIds,
                productos,
                fechaDesde.Date,
                fechaHasta.Date.AddDays(1).AddTicks(-1));

            return Json(new
            {
                success = true,
                data = ventas
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar vista previa de ventas.");

            return StatusCode(500, new
            {
                success = false,
                message = "No fue posible generar la vista previa de ventas."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerarVentas([FromBody] List<VentaPreviewDto> ventasDto)
    {
        try
        {
            if (ventasDto == null || ventasDto.Count == 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "No existen ventas para insertar."
                });
            }

            var total = await _ventaSeeder.GuardarAsync(ventasDto);

            return Json(new
            {
                success = true,
                message = $"{total} ventas insertadas correctamente.",
                total
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                success = false,
                message = ex.Message
            });
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Error de base de datos al insertar ventas.");

            return StatusCode(500, new
            {
                success = false,
                message = "No fue posible guardar las ventas en la base de datos."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado al insertar ventas.");

            return StatusCode(500, new
            {
                success = false,
                message = "Ocurrió un error al insertar las ventas."
            });
        }
    }

    private async Task<(List<int> UsuarioIds, List<Producto> Productos)> ObtenerDatosParaVentas()
    {
        var usuarioIds = await _dbContext.Usuarios
            .AsNoTracking()
            .Where(u => u.Activo)
            .Select(u => u.Id)
            .ToListAsync();

        var productos = await _dbContext.Productos
            .AsNoTracking()
            .Where(p => p.Activo && p.Precio > 0)
            .ToListAsync();

        return (usuarioIds, productos);
    }

    #endregion

    #region Dashboard

    [HttpGet]
    public async Task<IActionResult> ObtenerEstadisticas()
    {
        var totalUsuarios = await _dbContext.Usuarios.CountAsync();
        var totalProductos = await _dbContext.Productos.CountAsync();
        var totalCategorias = await _dbContext.Categorias.CountAsync();
        var totalVentas = await _dbContext.Ventas.CountAsync();

        var ultimaEjecucion = await _dbContext.SeederEjecuciones
            .AsNoTracking()
            .OrderByDescending(e => e.FechaEjecucion)
            .Select(e => new
            {
                e.TipoSeeder,
                e.RegistrosGenerados,
                e.FechaEjecucion
            })
            .FirstOrDefaultAsync();

        return Json(new
        {
            success = true,
            data = new
            {
                totalRegistros = totalUsuarios + totalProductos + totalCategorias + totalVentas,
                totalUsuarios,
                totalProductos,
                totalCategorias,
                totalVentas,
                ultimaEjecucion
            }
        });
    }

    #endregion

    #region Validaciones

    private static void ValidarCantidad(int cantidad)
    {
        if (cantidad < 1 || cantidad > 10000)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe estar entre 1 y 10,000.");
        }
    }

    private static void ValidarPrecios(decimal precioMinimo, decimal precioMaximo)
    {
        if (precioMinimo <= 0 || precioMaximo < precioMinimo)
        {
            throw new ArgumentException("El rango de precios no es válido.");
        }
    }

    private static void ValidarFechas(DateTime fechaDesde, DateTime fechaHasta)
    {
        if (fechaDesde.Date > fechaHasta.Date)
        {
            throw new ArgumentException("La fecha inicial no puede ser mayor que la fecha final.");
        }
    }

    #endregion

    #region Error

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }

    #endregion
}
