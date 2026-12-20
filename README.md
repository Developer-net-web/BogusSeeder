## Dashboard

![Dashboard de BogusSeeder](docs/images/BogusSeeder.png)

# BogusSeeder – Café Virtual

## 1. Descripción

BogusSeeder es una aplicación ASP.NET Core MVC desarrollada para generar datos ficticios y almacenarlos en la base de datos de Café Virtual.

Utiliza la biblioteca **Bogus** para generar información de prueba y permite visualizar los registros antes de insertarlos en SQL Server.

El objetivo es facilitar la creación de datos coherentes con el dominio de una cafetería.

## 2. Tecnologías utilizadas

- C#
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server 2014 Express
- Bogus
- JavaScript
- jQuery
- AJAX
- Bootstrap
- SQL Server Management Studio

## 3. Base de datos

**Nombre:** `CafeVirtualDB`

**Motor:** Microsoft SQL Server 2014 Express

**Versión:** `12.0.2000.8`

### Tablas principales

| Tabla | Descripción |
|---|---|
| Usuarios | Información de usuarios |
| Categorias | Categorías del catálogo |
| Productos | Productos de la cafetería |
| Ventas | Transacciones de venta |
| ProductosAuditoria | Auditoría de productos |
| SeederEjecuciones | Historial de ejecuciones de los generadores |

### Categorías iniciales

| Id | Nombre |
|---:|---|
| 1 | Snacks |
| 2 | Panadería |
| 3 | Promociones |
| 4 | Accesorios |
| 5 | Sándwiches |
| 6 | Bebidas frías |
| 7 | Cafés |
| 8 | Repostería |
| 9 | Postres |
| 10 | Tés e infusiones |

## 4. Arquitectura del proyecto

Estructura de referencia:

```text
BogusSeeder/
│
├── Controllers/
│   └── HomeController.cs
│
├── Data/
│   ├── DTOs/
│   │   ├── UsuarioPreviewDto.cs
│   │   ├── ProductoPreviewDto.cs
│   │   ├── CategoriaPreviewDto.cs
│   │   └── VentaPreviewDto.cs
│   │
│   ├── Models/
│   │   ├── CafeVirtualDbContext.cs
│   │   ├── Usuario.cs
│   │   ├── Producto.cs
│   │   ├── Categoria.cs
│   │   ├── Venta.cs
│   │   └── SeederEjecucion.cs
│   │
│   └── Seeders/
│       ├── UsuarioSeeder.cs
│       ├── ProductoSeeder.cs
│       ├── CategoriaSeeder.cs
│       └── VentaSeeder.cs
│
├── Views/
│   └── Home/
│       ├── Index.cshtml
│       ├── Usuarios.cshtml
│       ├── Productos.cshtml
│       ├── Categorias.cshtml
│       └── Ventas.cshtml
│
└── wwwroot/
    └── js/
        ├── index.js
        ├── usuarios.js
        ├── productos.js
        ├── categorias.js
        └── ventas.js
```

## 5. Configuración de Entity Framework Core

La conexión se configura desde `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "CafeVirtualDB": "Server=localhost;Database=CafeVirtualDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Registro del contexto en `Program.cs`:

```csharp
builder.Services.AddDbContext<CafeVirtualDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("CafeVirtualDB"),
        sqlOptions => sqlOptions.UseCompatibilityLevel(120)
    ));

builder.Services.AddTransient<UsuarioSeeder>();
builder.Services.AddTransient<ProductoSeeder>();
builder.Services.AddTransient<CategoriaSeeder>();
builder.Services.AddTransient<VentaSeeder>();
```

El nivel de compatibilidad 120 corresponde a SQL Server 2014.

## 6. Funcionamiento de los Seeders

Cada seeder tiene dos responsabilidades principales:

### Generar()

Genera registros ficticios mediante Bogus y devuelve las entidades para mostrar una vista previa.

### GuardarAsync()

Recibe los DTOs de la vista previa, valida la información, construye las entidades y las almacena mediante Entity Framework Core.

### Flujo de generación

```text
Usuario
   |
   v
Configura parámetros
   |
   v
Solicita vista previa
   |
   v
Controller
   |
   v
Seeder.Generar()
   |
   v
Muestra registros en pantalla
   |
   v
Usuario confirma
   |
   v
Controller
   |
   v
Seeder.GuardarAsync()
   |
   v
SQL Server
```

La vista previa y la persistencia son operaciones independientes. El usuario puede revisar los datos antes de guardarlos.

## 7. DTOs

Los DTOs transportan únicamente la información necesaria para insertar los registros.

### UsuarioPreviewDto

- Nombre
- Email
- FechaRegistro
- Activo

### ProductoPreviewDto

- Nombre
- Precio
- Stock
- CategoriaId
- Activo

### CategoriaPreviewDto

- Nombre
- Descripcion
- Activa

### VentaPreviewDto

- UsuarioId
- ProductoId
- Cantidad
- PrecioUnitario
- FechaVenta

Los DTOs no incluyen el identificador generado por SQL Server.

## 8. Validaciones implementadas

### Usuarios

- Cantidad entre 1 y 10,000.
- Validación de locale.
- Validación de antigüedad.
- Selección de usuarios activos o inactivos.
- Email único en base de datos.

### Productos

- Cantidad entre 1 y 10,000.
- Precio mayor que cero.
- Precio máximo compatible con `decimal(10,2)`.
- Stock no negativo.
- Categorías existentes y activas.
- Validación de longitud del nombre.

### Categorías

- Cantidad entre 1 y 10.
- Nombres definidos en un catálogo.
- Validación de duplicados.
- Validación de longitud de nombre y descripción.
- Comprobación de categorías existentes.

### Ventas

- Cantidad entre 1 y 10,000.
- Usuarios existentes y activos.
- Productos existentes y activos.
- Precio unitario válido.
- Cantidad mayor que cero.
- Rango de fechas válido.

## 9. Dashboard

El dashboard muestra tres indicadores:

1. Entidades disponibles.
2. Registros generados.
3. Última ejecución.

Los registros generados se calculan consultando:

```csharp
var totalUsuarios = await _dbContext.Usuarios.CountAsync();
var totalProductos = await _dbContext.Productos.CountAsync();
var totalCategorias = await _dbContext.Categorias.CountAsync();
var totalVentas = await _dbContext.Ventas.CountAsync();

var totalRegistros = totalUsuarios
    + totalProductos
    + totalCategorias
    + totalVentas;
```

### Historial de ejecuciones

Se propone la tabla `SeederEjecuciones`:

```sql
CREATE TABLE [dbo].[SeederEjecuciones]
(
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [TipoSeeder] VARCHAR(30) NOT NULL,
    [RegistrosGenerados] INT NOT NULL,
    [FechaEjecucion] DATETIME2(7) NOT NULL
        DEFAULT SYSDATETIME()
);
```

Esta tabla permite conocer qué seeder se ejecutó, cuántos registros insertó y cuándo ocurrió la ejecución.

La fecha de ejecución debe ser independiente de las fechas ficticias generadas por Bogus.

## 10. Limpieza de registros

Para eliminar los registros de las tablas y reiniciar sus identificadores se puede utilizar:

```sql
USE CafeVirtualDB;
GO

DELETE FROM dbo.Ventas;
DELETE FROM dbo.ProductosAuditoria;
DELETE FROM dbo.Productos;
DELETE FROM dbo.Usuarios;
DELETE FROM dbo.Categorias;

DBCC CHECKIDENT ('dbo.Ventas', RESEED, 0);
DBCC CHECKIDENT ('dbo.ProductosAuditoria', RESEED, 0);
DBCC CHECKIDENT ('dbo.Productos', RESEED, 0);
DBCC CHECKIDENT ('dbo.Usuarios', RESEED, 0);
DBCC CHECKIDENT ('dbo.Categorias', RESEED, 0);
GO
```

Este script presupone que no existen otras tablas con relaciones que impidan eliminar los registros. Si existen dependencias adicionales, deben eliminarse primero los registros dependientes.

`DELETE` permite trabajar con tablas referenciadas por claves foráneas, siempre que se respete el orden de eliminación.

## 11. Buenas prácticas aplicadas

- Separación de responsabilidades entre Controller y Seeder.
- Inyección de dependencias.
- Uso de DTOs para transportar información.
- Validación de datos en el servidor.
- Uso de operaciones asíncronas.
- Consultas de solo lectura con `AsNoTracking()` cuando corresponde.
- Protección antiforgery en las operaciones POST.
- Manejo de excepciones.
- Vista previa antes de persistir.
- Invalidación de vistas previas cuando cambian los parámetros.
- Uso de `UseSeed()` para generar escenarios reproducibles.

## 12. Consideraciones sobre UseSeed()

`UseSeed()` controla la semilla aleatoria de Bogus.

Ejemplo:

```csharp
var faker = new Faker<Producto>("es_MX")
    .UseSeed(12345)
    .RuleFor(p => p.Nombre, f => f.Commerce.ProductName())
    .RuleFor(p => p.Precio, f => f.Random.Decimal(30, 200));
```

Para Café Virtual se recomienda combinar:

- Catálogos personalizados de productos.
- Nombres y descripciones relacionados con cafetería.
- Bogus para precios, existencias y fechas.
- Semillas controladas para reproducir escenarios de prueba.

## 13. Próximas mejoras

- Completar la conexión del dashboard con los datos reales.
- Implementar el historial de ejecuciones en todos los seeders.
- Mostrar estadísticas individuales por entidad.
- Incorporar filtros por tipo de seeder y fecha.
- Agregar paginación al historial.
- Mejorar la generación de productos con catálogos específicos de cafetería.
- Incorporar pruebas unitarias para las validaciones.
- Evaluar la persistencia del historial y los datos generados mediante transacciones.

---

**Proyecto:** BogusSeeder  
**Dominio:** Café Virtual  
**Propósito:** Generación y persistencia de datos ficticios para pruebas y desarrollo.
