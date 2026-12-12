using System.Collections.Generic;

namespace TacosElRemolque.Models
{
    public class DetalleOrden
    {
        public int? IdDetalle { get; set; }
        public int IdOrden { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
        public string? TipoMasa { get; set; }
        public string? OpcionMaiz { get; set; }
        public string? Guiso { get; set; }
        public string? Observacion { get; set; }
        public string? ObservacionGuiso { get; set; }
        public int? GrupoPlato { get; set; }
        public int? ProductoPadreId { get; set; }
        public int Cantidad { get; set; } = 1;
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }

        public string DescripcionCompleta
        {
            get
            {
                if (ProductoNombre.StartsWith("└>"))
                    return ProductoNombre;
                return ProductoNombre;
            }
        }
    }
}