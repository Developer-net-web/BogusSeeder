using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BogusSeeder.Data.Models;

public partial class CafeVirtualDbContext : DbContext
{
    public CafeVirtualDbContext()
    {
    }

    public CafeVirtualDbContext(DbContextOptions<CafeVirtualDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<ProductosAuditorium> ProductosAuditoria { get; set; }

    public virtual DbSet<SeederEjecucione> SeederEjecuciones { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Venta> Ventas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=ALEJANDRO\\SQLEXPRESS;Database=CafeVirtualDB;Trusted_Connection=True; TrustServerCertificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC07932B5593");

            entity.HasIndex(e => e.Nombre, "UQ__Categori__75E3EFCF0E8428DF").IsUnique();

            entity.Property(e => e.Activa).HasDefaultValue(true);
            entity.Property(e => e.Descripcion)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Producto__3214EC079A7AD76B");

            entity.ToTable(tb => tb.HasTrigger("TR_Productos_Auditoria_Update"));

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Categoria).WithMany(p => p.Productos)
                .HasForeignKey(d => d.CategoriaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Productos_Categorias");
        });

        modelBuilder.Entity<ProductosAuditorium>(entity =>
        {
            entity.HasKey(e => e.IdAuditoria).HasName("PK__Producto__7FD13FA002C695A2");

            entity.Property(e => e.FechaCambio)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NombreAnterior)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NombreNuevo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PrecioAnterior).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PrecioNuevo).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<SeederEjecucione>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SeederEj__3214EC07052324D6");

            entity.Property(e => e.FechaEjecucion).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.TipoSeeder)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuarios__3214EC076FB2F76E");

            entity.HasIndex(e => e.Email, "UQ__Usuarios__A9D1053447F1519A").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Ventas__3214EC07869EDA88");

            entity.Property(e => e.FechaVenta).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Producto).WithMany(p => p.Venta)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ventas_Productos");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Venta)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ventas_Usuarios");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
