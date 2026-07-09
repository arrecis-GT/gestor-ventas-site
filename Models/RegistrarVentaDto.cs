namespace GestorVentasSite.Models
{
    public class RegistrarVentaDto
    {
        public int ClienteId { get; set; } = 0;
        public List<RegistrarDetalleDto> Detalle { get; set; } = new List<RegistrarDetalleDto>();
    }
}
