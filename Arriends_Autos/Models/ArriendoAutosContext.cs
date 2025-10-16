using System.Data.Entity;

namespace Arriends_Autos.Datos
{
    public class ArriendoAutosContext : DbContext
    {
        public ArriendoAutosContext() : base("name=ArriendoAutosDB")
        {
            this.Configuration.LazyLoadingEnabled = false;
            this.Configuration.ProxyCreationEnabled = false;
        }

        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<Autos> Autos { get; set; }
        public DbSet<Carrito> Carrito { get; set; }
        public DbSet<CarritoDetalle> CarritoDetalle { get; set; }
        public DbSet<Pagos> Pagos { get; set; }
        public DbSet<Reservas> Reservas { get; set; }
        public DbSet<DetalleReserva> DetalleReserva { get; set; }
        public DbSet<Facturas> Facturas { get; set; }
        public DbSet<DetalleFactura> DetalleFactura { get; set; }
        public DbSet<Imagenes> Imagenes { get; set; }
    }
}
