namespace GestorVentasSite.Models
{
    public class DetalleVentaDto
    {
        public int IdProducto { get; set; } = 0;
        public string NombreProducto { get; set; } = string.Empty;
        public int Cantidad { get; set; } = 0;
        public decimal PrecioUnitario { get; set; } = new Decimal(0);
        public decimal SubTotal { get; set; } = new Decimal(0);
    }
}
