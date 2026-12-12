using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TacosElRemolque.Models;

namespace TacosElRemolque.Logic
{
    public class ResultadoPromo
    {
        public decimal TotalBruto { get; set; }
        public decimal Descuento { get; set; }
        public decimal TotalConPromo { get; set; }
        public int PaquetesAplicados { get; set; }
        public string MensajeDesglose { get; set; } = "";
    }

    public static class PromoCalculator
    {
        // Constantes de la promoción
        private const int TACOS_MINIMOS_PROMO = 5;
        private const decimal PRECIO_TACO = 15m;
        private const decimal PRECIO_COCA_355 = 22m;
        private const decimal DESCUENTO_POR_PAQUETE = 7m;  // $7 de descuento por cada 5 tacos + 1 coca

        public static ResultadoPromo CalcularTotalConPromociones(List<DetalleOrden> detalles)
        {
            if (detalles == null || detalles.Count == 0)
            {
                return new ResultadoPromo { TotalBruto = 0, Descuento = 0, TotalConPromo = 0 };
            }

            // ============================================================
            // 1. CALCULAR TOTAL BRUTO (sin descuentos)
            // ============================================================
            decimal totalBruto = detalles.Sum(d => d.Subtotal);

            // ============================================================
            // 2. CONTAR TACOS (SOLO MAÍZ/HARINA) Y COCAS
            // ============================================================
            int totalTacos = 0;
            int totalCocas355 = 0;

            foreach (var detalle in detalles)
            {
                string nombre = detalle.ProductoNombre ?? "";

                // ✅ CONTAR TACOS — la promo es SOLO para Maíz/Harina ($14),
                //    los tacos de Vapor ($10) quedan excluidos.
                if (nombre.StartsWith("Tacos") || nombre.Contains("Tacos"))
                {
                    // La 2da línea del nombre indica la masa, ej: "(Vapor)", "(Maíz)", "(Harina)"
                    string[] lineasProducto = nombre.Split('\n');
                    string lineaMasa = lineasProducto.Length > 1 ? lineasProducto[1] : "";

                    bool esVapor = lineaMasa.IndexOf("Vapor", StringComparison.OrdinalIgnoreCase) >= 0;

                    if (!esVapor)
                    {
                        // Extraer todas las cantidades de guisos (ej: "Asado (3 pzas)")
                        var matches = Regex.Matches(nombre, @"\((\d+)\s*pzas\)");
                        foreach (Match match in matches)
                        {
                            if (int.TryParse(match.Groups[1].Value, out int cantidad))
                            {
                                totalTacos += cantidad;
                            }
                        }
                    }
                }

                // ✅ CONTAR COCA COLA 355ml VIDRIO
                if (nombre.Contains("Coca Cola 355ml Vidrio"))
                {
                    totalCocas355 += detalle.Cantidad;
                }
            }

            // ============================================================
            // 3. CALCULAR DESCUENTO DE LA PROMOCIÓN
            // ============================================================
            // VALIDACIÓN CORRECTA:
            // - Se necesitan MÍNIMO 5 tacos (Maíz/Harina, sin Vapor)
            // - Se necesita AL MENOS 1 Coca 355ml Vidrio
            // - Por cada 5 tacos + 1 coca = descuento de $7
            decimal descuento = 0;
            int paquetesAplicados = 0;
            string mensaje = "";

            if (totalTacos >= TACOS_MINIMOS_PROMO && totalCocas355 >= 1)
            {
                // Calcular cuántos paquetes de 5 tacos + 1 coca se pueden formar
                int paquetesPosibles = Math.Min(totalTacos / TACOS_MINIMOS_PROMO, totalCocas355);

                if (paquetesPosibles > 0)
                {
                    paquetesAplicados = paquetesPosibles;
                    descuento = paquetesAplicados * DESCUENTO_POR_PAQUETE;

                    mensaje = $"✅ Promoción aplicada: {paquetesAplicados}x (5 Tacos Maíz/Harina + 1 Coca 355ml)\n" +
                             $"   Descuento: ${descuento:F2} (${DESCUENTO_POR_PAQUETE} por paquete)";
                }
            }
            else if (totalTacos > 0 && totalTacos < TACOS_MINIMOS_PROMO && totalCocas355 > 0)
            {
                // Hay tacos y coca, pero menos de 5 tacos
                mensaje = $"⚠️ Promoción no aplica: Tienes {totalTacos} tacos (se necesitan mínimo {TACOS_MINIMOS_PROMO})";
            }
            else if (totalTacos >= TACOS_MINIMOS_PROMO && totalCocas355 == 0)
            {
                // Hay 5+ tacos pero sin coca
                mensaje = $"⚠️ Promoción no aplica: Tienes {totalTacos} tacos pero falta Coca 355ml Vidrio";
            }

            // ============================================================
            // 4. CALCULAR TOTAL CON PROMOCIÓN
            // ============================================================
            decimal totalConPromo = totalBruto - descuento;

            // ============================================================
            // 5. CREAR RESULTADO
            // ============================================================
            return new ResultadoPromo
            {
                TotalBruto = totalBruto,
                Descuento = descuento,
                TotalConPromo = totalConPromo,
                PaquetesAplicados = paquetesAplicados,
                MensajeDesglose = mensaje
            };
        }
    }
}