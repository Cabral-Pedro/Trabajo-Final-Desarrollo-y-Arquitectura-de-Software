using Microsoft.EntityFrameworkCore;
using System;
using Modelo;

namespace Modelo
{
    public class Context : DbContext
    {
        // Singleton
        private static Context _instancia;
        private static readonly object candado = new object();

        // Constructor sin parámetros necesario para EF en tiempo de diseño
        public Context() { }

        // Constructor para pruebas (no requerido en este caso, pero se puede dejar)
        public Context(DbContextOptions<Context> options) : base(options) { }

        public static Context Instancia
        {
            get
            {
                if (_instancia == null)
                {
                    lock (candado)
                    {
                        _instancia ??= new Context();
                    }
                }
                return _instancia;
            }
        }

        // Cadena de conexión a tu SQL Server LocalDB
        private string cadenaConexion = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Tienda;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";

        // DbSets
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<DetalleFactura> DetallesFactura { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(cadenaConexion);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Discriminadores para herencia
            modelBuilder.Entity<Cliente>()
                .HasDiscriminator<string>("TipoCliente")
                .HasValue<ClienteParticular>("Particular")
                .HasValue<ClienteEmpresa>("Empresa");

            modelBuilder.Entity<Producto>()
                .HasDiscriminator<string>("TipoProducto")
                .HasValue<ProductoAccesorio>("Accesorio")
                .HasValue<ProductoElectronico>("Electronico");

            base.OnModelCreating(modelBuilder);
        }
    }
}
