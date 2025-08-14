namespace AuthAPI.Models
{
    public class ContratacionServicio
    {
        public int Id { get; set; }
        public string NombreProducto { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaContratacion { get; set; }
        public DateTime FechaPago { get; set; }
        public int Estatus { get; set; } 
    }

}
