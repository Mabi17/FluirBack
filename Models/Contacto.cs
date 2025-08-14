namespace AuthAPI.Models
{
    public class Contacto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string Compania { get; set; }
        public bool Infraestructura { get; set; }
        public int? EstadoInfra { get; set; }
        public DateTime? FechaValoracion { get; set; }
        public string Comentario { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    }
}
