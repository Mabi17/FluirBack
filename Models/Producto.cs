namespace AuthAPI.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public decimal Costo { get; set; }
        public string Descripcion { get; set; } = null!;
    }

}
