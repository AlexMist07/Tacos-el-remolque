using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace TacosElRemolque.Logic
{
    public static class RawPrinterHelper
    {
        public static bool PrintRaw(string printerName, string text)
        {
            try
            {
                PrintDocument pd = new PrintDocument();
                pd.PrinterSettings.PrinterName = printerName;
                pd.PrinterSettings.Copies = 1;

                // ✅ AHORA USA 12 (el tamaño que te gusta)
                Font printFont = new Font("Consolas", 12, FontStyle.Bold);

                pd.PrintPage += (s, e) =>
                {
                    if (e.Graphics != null)
                    {
                        float leftMargin = 10;
                        float topMargin = 10;
                        
                        string[] lines = text.Split('\n');
                        float yPos = topMargin;
                        float lineHeight = printFont.GetHeight(e.Graphics) + 1;
                        
                        foreach (string line in lines)
                        {
                            if (!string.IsNullOrEmpty(line))
                            {
                                e.Graphics.DrawString(
                                    line.TrimEnd('\r'), 
                                    printFont, 
                                    Brushes.Black, 
                                    leftMargin, 
                                    yPos
                                );
                            }
                            yPos += lineHeight;
                        }
                    }
                };

                PrintDialog prntDlg = new PrintDialog { Document = pd };
                if (prntDlg.ShowDialog() == DialogResult.OK)
                {
                    pd.Print();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al imprimir: {ex.Message}", "Error");
                return false;
            }
        }

        public static string GetDefaultPrinter()
        {
            try
            {
                return new PrinterSettings().PrinterName;
            }
            catch
            {
                return "";
            }
        }
    }
}