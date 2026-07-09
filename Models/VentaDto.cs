namespace GestorVentasSite.Models
{
    public class VentaDto
    {
        public int IdVenta { get; set; } = 0;
        public DateOnly Fecha { get; set; } = new DateOnly();
        public int ClienteId { get; set; } = 0;
        public string NombreCliente { get; set; } = string.Empty;
        public List<DetalleVentaDto> Detalle { get; set; } = new List<DetalleVentaDto>();
    }
}
