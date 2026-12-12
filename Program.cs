// ============================================================
// Program.cs — Punto de entrada de la aplicación
// ============================================================
using System;
using System.Windows.Forms;
using TacosElRemolque.Forms;

namespace TacosElRemolque
{
    internal static class Program
    {
        [STAThread]
static void Main()
{
    Application.SetHighDpiMode(HighDpiMode.PerMonitorV2); // ← único cambio
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);
    System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
    Application.Run(new MainForm());
}
    }
}