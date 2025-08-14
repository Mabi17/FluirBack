namespace AuthAPI.DTOs
{
    public class ProductoNuevoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Costo { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }
}
