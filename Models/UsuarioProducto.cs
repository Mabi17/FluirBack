namespace AuthAPI.Models
{
    public class UsuarioProducto
    {
        public int Id { get; set; }
        public string UsuarioId { get; set; } = null!;
        public AppUser Usuario { get; set; } = null!;

        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;
    }

}
