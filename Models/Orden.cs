// ============================================================
// Models/Orden.cs
// Entidad que representa una orden/cuenta de mesa
// ============================================================
using System;
using System.Collections.Generic;
using System.Linq; // ✅ Agregar para usar Sum()

namespace TacosElRemolque.Models
{
    public class Orden
    {
        public int     IdOrden       { get; set; }
        public string  NumeroMesa    { get; set; } = string.Empty;
        public DateTime HoraApertura { get; set; }
        public DateTime? HoraCierre  { get; set; }   // null = orden abierta
        public string  Estado        { get; set; } = "Abierta";
        public decimal Total         { get; set; }
        public decimal DescuentoPromo { get; set; }
        public string? MetodoPago    { get; set; }
        public string? NotaGlobal    { get; set; } // ✅ NUEVO: Nota general del ticket (ej: "Cliente prefiere mesa cerca de la ventana")

        // Líneas de detalle cargadas en memoria
        public List<DetalleOrden> Detalles { get; set; } = new();

        // Propiedad calculada: total bruto sin descuentos
        public decimal TotalBruto =>
            Detalles.Sum(d => d.Subtotal);

        // Resumen para mostrar en la lista de mesas
        public override string ToString() =>
            $"{NumeroMesa} — ${Total:F2} ({Estado})";
    }
}