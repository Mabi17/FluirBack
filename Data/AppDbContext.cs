using AuthAPI.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AuthAPI.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected AppDbContext()
        {
        }
        public DbSet<Contacto> Contactos { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<UsuarioProducto> UsuarioProductos { get; set; }
        public DbSet<ContratacionServicio> Contrataciones { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<UsuarioProducto>()
                .HasOne(up => up.Usuario)
                .WithMany()
                .HasForeignKey(up => up.UsuarioId);

            builder.Entity<UsuarioProducto>()
                .HasOne(up => up.Producto)
                .WithMany()
                .HasForeignKey(up => up.ProductoId);
        }
    }
}
