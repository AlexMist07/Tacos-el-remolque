using System;

namespace TacosElRemolque.Logic
{
    public static class TicketFormatter
    {
        // ✅ AJUSTADO para tamaño de letra 12 en 80mm
        private const int WIDTH = 30;

        public static string Centrar(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";
            if (texto.Length > WIDTH) texto = texto.Substring(0, WIDTH);
            int padding = (WIDTH - texto.Length) / 2;
            return texto.PadLeft(padding + texto.Length).PadRight(WIDTH);
        }

        public static string Separador() => new string('=', WIDTH);
        public static string Linea() => new string('-', WIDTH);

        public static string Producto(int cantidad, string nombre, decimal precio)
        {
            if (nombre.Length > 16) nombre = nombre.Substring(0, 13) + "...";
            return string.Format("{0,-4} {1,-16} ${2,6:F2}", cantidad, nombre, precio);
        }

        public static string Guiso(string texto)
        {
            if (texto.Length > 26) texto = texto.Substring(0, 23) + "...";
            return $"  {texto}";
        }

        public static string Encabezado()
        {
            return string.Format("{0,-4} {1,-16} {2,6}", "CANT", "PRODUCTO", "TOTAL");
        }

        public static string Total(string label, decimal valor)
        {
            return string.Format("{0,-18} ${1,9:F2}", label, valor);
        }

        public static string TotalNegativo(string label, decimal valor)
        {
            return string.Format("{0,-18} -${1,8:F2}", label, valor);
        }

        public static string WrapText(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";
            if (texto.Length <= WIDTH) return texto;

            string resultado = "";
            for (int i = 0; i < texto.Length; i += WIDTH)
            {
                int length = Math.Min(WIDTH, texto.Length - i);
                resultado += texto.Substring(i, length) + "\n";
            }
            return resultado.TrimEnd('\n');
        }

        public static string Titulo(string texto)
        {
            return Centrar(texto.ToUpper());
        }
    }
}