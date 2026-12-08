using Barberia.BLL.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Barberia.DAL.Contexto;

public class BarberiaContexto : DbContext
{
    public BarberiaContexto(DbContextOptions<BarberiaContexto> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Servicio> Servicios => Set<Servicio>();
    public DbSet<Cita> Citas => Set<Cita>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<Comision> Comisiones => Set<Comision>();
    public DbSet<ConsumoProducto> ConsumosProductos => Set<ConsumoProducto>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Cita>()
        .HasOne<Cliente>()
        .WithMany()
        .HasForeignKey(c => c.ClienteId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Cita>()
        .HasOne<Empleado>()
        .WithMany()
        .HasForeignKey(c => c.EmpleadoId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Cita>()
        .HasOne<Servicio>()
        .WithMany()
        .HasForeignKey(c => c.ServicioId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Pago>()
        .HasOne<Cita>()
        .WithMany()
        .HasForeignKey(p => p.CitaId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Producto>()
        .HasOne<Categoria>()
        .WithMany()
        .HasForeignKey(p => p.CategoriaId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Comision>()
        .HasOne<Empleado>()
        .WithMany()
        .HasForeignKey(c => c.EmpleadoId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Comision>()
        .HasOne<Cita>()
        .WithMany()
        .HasForeignKey(c => c.CitaId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<ConsumoProducto>()
        .HasOne<Cita>()
        .WithMany()
        .HasForeignKey(c => c.CitaId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<ConsumoProducto>()
        .HasOne<Producto>()
        .WithMany()
        .HasForeignKey(c => c.ProductoId)
        .OnDelete(DeleteBehavior.Restrict);
}
    
}
