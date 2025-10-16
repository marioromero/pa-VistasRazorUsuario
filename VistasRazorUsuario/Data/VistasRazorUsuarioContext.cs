using Microsoft.EntityFrameworkCore;
using System.Threading;
using VistasRazorUsuario.Models;

namespace VistasRazorUsuario.Data
{
    public class VistasRazorUsuarioContext : DbContext
    {
        public VistasRazorUsuarioContext(DbContextOptions<VistasRazorUsuarioContext> options) : base(options)
        {
        }

        /* DbSet indica el modelo que se va a mapear (reflejar) a la base de datos */
        public DbSet<Rol> Roles { get; set; }

        public DbSet<User> Usuarios { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Acá se pueden cargar los datos iniciales de la base de datos

            modelBuilder.Entity<Rol>().HasData(new Rol
            {
                Id = 1,
                Nombre = "Administrador"
            });

            modelBuilder.Entity<Rol>().HasData(new Rol
            {
                Id = 2,
                Nombre = "Empleado"
            });

        }

    }
}
