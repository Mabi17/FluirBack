namespace AuthAPI.DTOs
{
    public class ComentarioDto
    {
        public int Id { get; set; }

        public string UsuarioId { get; set; } = null!;
        public string Texto { get; set; } = null!;
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
    }
}
