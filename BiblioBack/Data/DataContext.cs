using BiblioConector.Entidades;
using Microsoft.EntityFrameworkCore;

namespace BiblioBack.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<Libro> Libros { get; set; }
        public DbSet<Lector> Lectores { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Libro>(e =>
            {
                e.ToTable("libros");
                e.HasKey(l => l.Codigo);
                e.Property(l => l.Codigo).HasColumnName("codigo").ValueGeneratedNever();
                e.Property(l => l.Titulo).HasColumnName("titulo").IsRequired();
                e.Property(l => l.Autor).HasColumnName("autor").IsRequired();
                e.Property(l => l.Estado).HasColumnName("estado").HasDefaultValue("Disponible");
            });

            modelBuilder.Entity<Lector>(e =>
            {
                e.ToTable("lectores");
                e.HasKey(l => l.Identificacion);
                e.Property(l => l.Identificacion).HasColumnName("identificacion").ValueGeneratedNever();
                e.Property(l => l.Nombre).HasColumnName("nombre").IsRequired();
                e.Property(l => l.Tipo).HasColumnName("tipo").IsRequired();
                e.Property(l => l.Telefono).HasColumnName("telefono");
            });

            modelBuilder.Entity<Prestamo>(e =>
            {
                e.ToTable("prestamos");
                e.HasKey(p => p.IdPrestamo);
                e.Property(p => p.IdPrestamo).HasColumnName("id_prestamo").ValueGeneratedOnAdd();
                e.Property(p => p.IdentificacionLector).HasColumnName("identificacion_lector");
                e.Property(p => p.CodigoLibro).HasColumnName("codigo_libro");
                e.Property(p => p.FechaPrestamo).HasColumnName("fecha_prestamo").HasDefaultValueSql("GETDATE()");
                e.Property(p => p.FechaDevolucion).HasColumnName("fecha_devolucion");
                e.Property(p => p.EstadoPrestamo).HasColumnName("estado_prestamo").HasDefaultValue("Activo");

                e.HasOne(p => p.Lector)
                    .WithMany(l => l.Prestamos)
                    .HasForeignKey(p => p.IdentificacionLector)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(p => p.Libro)
                    .WithMany(l => l.Prestamos)
                    .HasForeignKey(p => p.CodigoLibro)
                    .OnDelete(DeleteBehavior.Restrict);
            });

        }
    }
}
