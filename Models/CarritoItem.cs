namespace PostreriaProyecto.Models
{
    public class CarritoItem
    {
        public int PostreId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string Emoji { get; set; } = string.Empty;
        public int Cantidad { get; set; } = 1;
        public decimal Subtotal => Precio * Cantidad;
    }
}
