using Bogus;
using BogusSeeder.Data.DTOs;
using BogusSeeder.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BogusSeeder.Data.Seeders;

public class ProductoSeeder
{
    private readonly CafeVirtualDbContext _dbContext;

    public ProductoSeeder(CafeVirtualDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<Producto> Generar(int cantidad, IEnumerable<int> categoriaIds, decimal precioMinimo, decimal precioMaximo)
    {
        if (cantidad < 1 || cantidad > 10000)
            throw new ArgumentOutOfRangeException(nameof(cantidad));

        if (precioMinimo <= 0 || precioMaximo < precioMinimo)
            throw new ArgumentException("El rango de precios no es válido.");

        if (precioMaximo > 99999999.99m)
            throw new ArgumentOutOfRangeException(nameof(precioMaximo));

        var categorias = categoriaIds
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        if (categorias.Count == 0)
            throw new InvalidOperationException("No existen categorías disponibles para generar productos.");

        var faker = new Faker<Producto>("es_MX")
            .RuleFor(p => p.Nombre, f => f.Commerce.ProductName())
            .RuleFor(p => p.Precio, f =>
                Math.Round(
                    f.Random.Decimal(precioMinimo, precioMaximo),
                    2,
                    MidpointRounding.AwayFromZero))
            .RuleFor(p => p.Stock, f => f.Random.Int(0, 500))
            .RuleFor(p => p.CategoriaId, f => f.PickRandom(categorias))
            .RuleFor(p => p.Activo, f => f.Random.Bool(0.85f));

        return faker.Generate(cantidad);
    }

    //private readonly Dictionary<int, string[]> _productosPorCategoria = new()
    //{
    //    // 1. Snacks
    //    [1] =
    //    [
    //        "Papas Fritas",
    //        "Papas con Chile",
    //        "Nachos con Queso",
    //        "Palomitas de Maíz",
    //        "Cacahuates Enchilados",
    //        "Mix de Frutos Secos",
    //        "Barra de Granola",
    //        "Galletas Saladas"
    //    ],

    //    // 2. Panadería
    //    [2] =
    //    [
    //        "Croissant de Mantequilla",
    //        "Croissant de Chocolate",
    //        "Dona Glaseada",
    //        "Dona de Chocolate",
    //        "Muffin de Arándanos",
    //        "Muffin de Chocolate",
    //        "Rol de Canela",
    //        "Concha de Vainilla",
    //        "Cuernito de Mantequilla",
    //        "Panqué de Nuez"
    //    ],

    //    // 3. Promociones
    //    [3] =
    //    [
    //        "Combo Café Americano y Croissant",
    //        "Combo Capuchino y Dona",
    //        "Combo Latte y Brownie",
    //        "Combo Café y Sándwich",
    //        "Desayuno Americano",
    //        "Paquete de Café para Dos",
    //        "Combo Frappé y Galletas"
    //    ],

    //    // 4. Accesorios
    //    [4] =
    //    [
    //        "Taza de Cerámica",
    //        "Termo para Café",
    //        "Vaso Térmico",
    //        "Botella Reutilizable",
    //        "Prensa Francesa",
    //        "Cafetera Italiana",
    //        "Filtro Reutilizable",
    //        "Bolsa de Café Molido"
    //    ],

    //    // 5. Sándwiches
    //    [5] =
    //    [
    //        "Sándwich de Jamón y Queso",
    //        "Sándwich de Pollo",
    //        "Sándwich Vegetariano",
    //        "Sándwich de Atún",
    //        "Panini Italiano",
    //        "Panini de Tres Quesos",
    //        "Baguette de Pollo",
    //        "Bagel de Queso Crema"
    //    ],

    //    // 6. Bebidas frías
    //    [6] =
    //    [
    //        "Frappé de Café",
    //        "Frappé de Chocolate",
    //        "Frappé de Vainilla",
    //        "Frappé de Oreo",
    //        "Cold Brew",
    //        "Café Helado",
    //        "Latte Helado",
    //        "Mocha Helado",
    //        "Malteada de Fresa",
    //        "Malteada de Chocolate",
    //        "Chocolate Frío",
    //        "Limonada Natural"
    //    ],

    //    // 7. Cafés
    //    [7] =
    //    [
    //        "Café Americano",
    //        "Espresso",
    //        "Espresso Doble",
    //        "Capuchino",
    //        "Café Latte",
    //        "Café Mocha",
    //        "Café Macchiato",
    //        "Café Cortado",
    //        "Café Moka Blanco",
    //        "Café con Leche"
    //    ],

    //    // 8. Repostería
    //    [8] =
    //    [
    //        "Pastel de Zanahoria",
    //        "Pastel de Chocolate",
    //        "Pastel Red Velvet",
    //        "Pay de Limón",
    //        "Tarta de Manzana",
    //        "Tiramisú",
    //        "Flan Napolitano",
    //        "Tarta de Frutas",
    //        "Pastel de Tres Leches"
    //    ],

    //    // 9. Postres
    //    [9] =
    //    [
    //        "Cheesecake de Fresa",
    //        "Cheesecake de Oreo",
    //        "Brownie de Chocolate",
    //        "Galleta con Chispas de Chocolate",
    //        "Galleta de Avena",
    //        "Helado de Vainilla",
    //        "Helado de Chocolate",
    //        "Mousse de Chocolate",
    //        "Panna Cotta"
    //    ],

    //    // 10. Tés e infusiones
    //    [10] =
    //    [
    //        "Té Verde",
    //        "Té Negro",
    //        "Té Chai",
    //        "Té de Manzanilla",
    //        "Té de Frutos Rojos",
    //        "Té de Hierbabuena",
    //        "Matcha Latte",
    //        "Matcha Helado",
    //        "Infusión de Jamaica",
    //        "Té de Limón"
    //    ]
    //};

    //public List<Producto> Generar(int cantidad, IEnumerable<int> categoriaIds, decimal precioMinimo, decimal precioMaximo)
    //{
    //    if (cantidad < 1 || cantidad > 10000)
    //        throw new ArgumentOutOfRangeException(nameof(cantidad));

    //    if (precioMinimo <= 0 || precioMaximo < precioMinimo)
    //        throw new ArgumentException("El rango de precios no es válido.");

    //    if (precioMaximo > 99999999.99m)
    //        throw new ArgumentOutOfRangeException(nameof(precioMaximo));

    //    var categorias = categoriaIds
    //        .Where(id => id > 0 && _productosPorCategoria.ContainsKey(id))
    //        .Distinct()
    //        .ToList();

    //    if (categorias.Count == 0)
    //        throw new InvalidOperationException(
    //            "No existen categorías válidas para generar productos.");

    //    var faker = new Faker<Producto>("es_MX")
    //        .RuleFor(p => p.Nombre, (f, p) =>
    //            f.PickRandom(_productosPorCategoria[p.CategoriaId]))
    //        .RuleFor(p => p.Precio, f =>
    //            Math.Round(
    //                f.Random.Decimal(precioMinimo, precioMaximo),
    //                2,
    //                MidpointRounding.AwayFromZero))
    //        .RuleFor(p => p.Stock, f => f.Random.Int(0, 500))
    //        .RuleFor(p => p.CategoriaId, f => f.PickRandom(categorias))
    //        .RuleFor(p => p.Activo, f => f.Random.Bool(0.85f));

    //    return faker.Generate(cantidad);
    //}

    #region Guardar

    public async Task<int> GuardarAsync(IEnumerable<ProductoPreviewDto> productos)
    {
        if (productos == null)
            throw new ArgumentNullException(nameof(productos));

        var lista = productos.ToList();

        if (lista.Count == 0 || lista.Count > 10000)
            throw new ArgumentOutOfRangeException(nameof(productos), "La cantidad de productos debe estar entre 1 y 10000.");

        if (lista.Any(p =>
            p == null ||
            string.IsNullOrWhiteSpace(p.Nombre) ||
            p.Nombre.Trim().Length > 150 ||
            p.Precio <= 0 ||
            p.Precio > 99999999.99m ||
            decimal.Round(p.Precio, 2) != p.Precio ||
            p.Stock < 0 ||
            p.CategoriaId <= 0))
        {
            throw new ArgumentException("Uno o más productos contienen datos inválidos.", nameof(productos));
        }

        var categoriaIds = lista
            .Select(p => p.CategoriaId)
            .Distinct()
            .ToList();

        var categoriasExistentes = await _dbContext.Categorias
            .Where(c => categoriaIds.Contains(c.Id) && c.Activa)
            .Select(c => c.Id)
            .ToListAsync();

        if (categoriasExistentes.Count != categoriaIds.Count)
            throw new InvalidOperationException("Una o más categorías no existen o están inactivas.");

        var nuevosProductos = lista.Select(p => new Producto
        {
            Nombre = p.Nombre.Trim(),
            Precio = p.Precio,
            Stock = p.Stock,
            CategoriaId = p.CategoriaId,
            Activo = p.Activo
        }).ToList();

        _dbContext.Productos.AddRange(nuevosProductos);

        _dbContext.SeederEjecuciones.Add(new SeederEjecucione
        {
            TipoSeeder = "Productos",
            RegistrosGenerados = nuevosProductos.Count,
            FechaEjecucion = DateTime.Now
        });

        return await _dbContext.SaveChangesAsync();
    }

    #endregion
}
