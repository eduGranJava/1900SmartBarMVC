using System.Data.Entity;
using System.ComponentModel.DataAnnotations;

namespace BarLounge1900Web.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Username { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }

    public class Mesa
    {
        [Key]
        public int Id { get; set; }
        public int Numero { get; set; }
        public int Capacidad { get; set; }
    }

    public class InventarioItem
    {
        [Key]
        public int Id { get; set; }
        public string Producto { get; set; }
        public int Cantidad { get; set; }
    }

    public class Pedido
    {
        [Key]
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public decimal Total { get; set; }
    }

    public class Empleado
    {
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Salario { get; set; }
    }

    // Esta es la clase que representa la Base de Datos
    public class BarLoungeContext : DbContext
    {
        public BarLoungeContext() : base("name=BarLoungeDb")
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Mesa> Mesas { get; set; }
        public DbSet<InventarioItem> InventarioItems { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
    }
}