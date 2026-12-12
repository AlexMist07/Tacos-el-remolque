using System;
using System.Data;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace TacosElRemolque.Logic
{
    public static class ExcelExporter
    {
        public static void ExportarReporteDiario(
            DateTime fecha,
            decimal totalComidas,
            decimal totalBebidas,
            decimal totalEnvios,
            decimal totalGeneral,
            decimal totalEfectivo,
            decimal totalTarjeta,
            decimal totalTransferencia,
            decimal totalOtros,
            int numOrdenes,
            decimal totalDescuentos,
            DataTable ordenesDetalle,
            DataTable productosTop,
            DataTable guisosTop,
            string rutaArchivo)
        {
            // Para EPPlus 5.x
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            
            // ============================================================
            // HOJA 1: RESUMEN GENERAL
            // ============================================================
            var wsResumen = package.Workbook.Worksheets.Add("Resumen");
            
            wsResumen.Cells["A1"].Value = $"REPORTE DE VENTAS - {fecha:dd/MM/yyyy}";
            wsResumen.Cells["A1"].Style.Font.Size = 16;
            wsResumen.Cells["A1"].Style.Font.Bold = true;
            wsResumen.Cells["A1:D1"].Merge = true;
            
            int row = 3;
            wsResumen.Cells[$"A{row}"].Value = "Métrica";
            wsResumen.Cells[$"B{row}"].Value = "Valor";
            wsResumen.Cells[$"A{row}:B{row}"].Style.Font.Bold = true;
            wsResumen.Cells[$"A{row}:B{row}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            wsResumen.Cells[$"A{row}:B{row}"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            
            row++;
            wsResumen.Cells[$"A{row}"].Value = "Órdenes cerradas";
            wsResumen.Cells[$"B{row}"].Value = numOrdenes;
            row++;
            
            wsResumen.Cells[$"A{row}"].Value = "Total General";
            wsResumen.Cells[$"B{row}"].Value = totalGeneral;
            wsResumen.Cells[$"B{row}"].Style.Numberformat.Format = "$#,##0.00";
            row++;
            
            wsResumen.Cells[$"A{row}"].Value = "Total Descuentos";
            wsResumen.Cells[$"B{row}"].Value = totalDescuentos;
            wsResumen.Cells[$"B{row}"].Style.Numberformat.Format = "$#,##0.00";
            row += 2;
            
            wsResumen.Cells[$"A{row}"].Value = "DESGLOSE POR VENTAS";
            wsResumen.Cells[$"A{row}:B{row}"].Style.Font.Bold = true;
            wsResumen.Cells[$"A{row}:B{row}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            wsResumen.Cells[$"A{row}:B{row}"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
            row++;
            
            wsResumen.Cells[$"A{row}"].Value = "Comidas";
            wsResumen.Cells[$"B{row}"].Value = totalComidas;
            wsResumen.Cells[$"B{row}"].Style.Numberformat.Format = "$#,##0.00";
            row++;
            
            wsResumen.Cells[$"A{row}"].Value = "Bebidas";
            wsResumen.Cells[$"B{row}"].Value = totalBebidas;
            wsResumen.Cells[$"B{row}"].Style.Numberformat.Format = "$#,##0.00";
            row++;
            
            wsResumen.Cells[$"A{row}"].Value = "Envíos";
            wsResumen.Cells[$"B{row}"].Value = totalEnvios;
            wsResumen.Cells[$"B{row}"].Style.Numberformat.Format = "$#,##0.00";
            row += 2;
            
            wsResumen.Cells[$"A{row}"].Value = "DESGLOSE POR PAGO";
            wsResumen.Cells[$"A{row}:B{row}"].Style.Font.Bold = true;
            wsResumen.Cells[$"A{row}:B{row}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            wsResumen.Cells[$"A{row}:B{row}"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen);
            row++;
            
            wsResumen.Cells[$"A{row}"].Value = "Efectivo";
            wsResumen.Cells[$"B{row}"].Value = totalEfectivo;
            wsResumen.Cells[$"B{row}"].Style.Numberformat.Format = "$#,##0.00";
            row++;
            
            wsResumen.Cells[$"A{row}"].Value = "Tarjeta";
            wsResumen.Cells[$"B{row}"].Value = totalTarjeta;
            wsResumen.Cells[$"B{row}"].Style.Numberformat.Format = "$#,##0.00";
            row++;
            
            wsResumen.Cells[$"A{row}"].Value = "Transferencia";
            wsResumen.Cells[$"B{row}"].Value = totalTransferencia;
            wsResumen.Cells[$"B{row}"].Style.Numberformat.Format = "$#,##0.00";
            row++;
            
            if (totalOtros > 0)
            {
                wsResumen.Cells[$"A{row}"].Value = "Otros";
                wsResumen.Cells[$"B{row}"].Value = totalOtros;
                wsResumen.Cells[$"B{row}"].Style.Numberformat.Format = "$#,##0.00";
                row++;
            }
            
            wsResumen.Column(1).Width = 30;
            wsResumen.Column(2).Width = 20;

            // ============================================================
            // HOJA 2: TOP PRODUCTOS
            // ============================================================
            var wsProductos = package.Workbook.Worksheets.Add("Top Productos");
            
            wsProductos.Cells["A1"].Value = $"TOP 10 PRODUCTOS MÁS VENDIDOS - {fecha:dd/MM/yyyy}";
            wsProductos.Cells["A1"].Style.Font.Size = 14;
            wsProductos.Cells["A1"].Style.Font.Bold = true;
            wsProductos.Cells["A1:D1"].Merge = true;
            
            int rowProd = 3;
            wsProductos.Cells[$"A{rowProd}"].Value = "Producto";
            wsProductos.Cells[$"B{rowProd}"].Value = "Cantidad Total";
            wsProductos.Cells[$"C{rowProd}"].Value = "Total Vendido";
            wsProductos.Cells[$"D{rowProd}"].Value = "Número de Órdenes";
            wsProductos.Cells[$"A{rowProd}:D{rowProd}"].Style.Font.Bold = true;
            wsProductos.Cells[$"A{rowProd}:D{rowProd}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            wsProductos.Cells[$"A{rowProd}:D{rowProd}"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            
            int dataRowProd = rowProd + 1;
            foreach (DataRow drProd in productosTop.Rows)
            {
                wsProductos.Cells[$"A{dataRowProd}"].Value = drProd["Producto"].ToString();
                wsProductos.Cells[$"B{dataRowProd}"].Value = drProd["CantidadTotal"];
                wsProductos.Cells[$"C{dataRowProd}"].Value = drProd["TotalVendido"];
                wsProductos.Cells[$"C{dataRowProd}"].Style.Numberformat.Format = "$#,##0.00";
                wsProductos.Cells[$"D{dataRowProd}"].Value = drProd["NumeroOrdenes"];
                dataRowProd++;
            }
            
            wsProductos.Column(1).Width = 30;
            wsProductos.Column(2).Width = 15;
            wsProductos.Column(3).Width = 20;
            wsProductos.Column(4).Width = 18;

            // ============================================================
            // HOJA 3: TOP GUISOS
            // ============================================================
            var wsGuisos = package.Workbook.Worksheets.Add("Top Guisos");
            
            if (guisosTop.Rows.Count == 0)
            {
                wsGuisos.Cells["A1"].Value = $"TOP GUISOS - {fecha:dd/MM/yyyy}";
                wsGuisos.Cells["A2"].Value = "No hay datos de guisos para mostrar.";
                wsGuisos.Column(1).Width = 30;
            }
            else
            {
                wsGuisos.Cells["A1"].Value = $"TOP 10 GUISOS MÁS POPULARES - {fecha:dd/MM/yyyy}";
                wsGuisos.Cells["A1"].Style.Font.Size = 14;
                wsGuisos.Cells["A1"].Style.Font.Bold = true;
                wsGuisos.Cells["A1:C1"].Merge = true;
                
                int rowGuiso = 3;
                wsGuisos.Cells[$"A{rowGuiso}"].Value = "Guiso";
                wsGuisos.Cells[$"B{rowGuiso}"].Value = "Cantidad Total";
                wsGuisos.Cells[$"C{rowGuiso}"].Value = "Número de Órdenes";
                wsGuisos.Cells[$"A{rowGuiso}:C{rowGuiso}"].Style.Font.Bold = true;
                wsGuisos.Cells[$"A{rowGuiso}:C{rowGuiso}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                wsGuisos.Cells[$"A{rowGuiso}:C{rowGuiso}"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                
                int dataRowGuiso = rowGuiso + 1;
                foreach (DataRow drGuiso in guisosTop.Rows)
                {
                    string guiso = drGuiso[0]?.ToString() ?? "Sin nombre";
                    int cantidadTotal = drGuiso[1] != null ? Convert.ToInt32(drGuiso[1]) : 0;
                    int numeroUsos = drGuiso[2] != null ? Convert.ToInt32(drGuiso[2]) : 0;
                    
                    wsGuisos.Cells[$"A{dataRowGuiso}"].Value = guiso;
                    wsGuisos.Cells[$"B{dataRowGuiso}"].Value = cantidadTotal;
                    wsGuisos.Cells[$"C{dataRowGuiso}"].Value = numeroUsos;
                    dataRowGuiso++;
                }
                
                wsGuisos.Column(1).Width = 30;
                wsGuisos.Column(2).Width = 18;
                wsGuisos.Column(3).Width = 18;
            }

            // ============================================================
            // HOJA 4: DETALLE DE ÓRDENES
            // ============================================================
            var wsDetalle = package.Workbook.Worksheets.Add("Detalle Órdenes");
            
            wsDetalle.Cells["A1"].Value = $"DETALLE DE ÓRDENES - {fecha:dd/MM/yyyy}";
            wsDetalle.Cells["A1"].Style.Font.Size = 14;
            wsDetalle.Cells["A1"].Style.Font.Bold = true;
            wsDetalle.Cells["A1:H1"].Merge = true;
            
            int rowDet = 3;
            string[] headers = { "Folio", "Servicio", "Hora", "Cierre", "Cliente", "Total", "Método Pago", "Nota" };
            for (int i = 0; i < headers.Length; i++)
            {
                wsDetalle.Cells[$"{GetColumnLetter(i + 1)}{rowDet}"].Value = headers[i];
                wsDetalle.Cells[$"{GetColumnLetter(i + 1)}{rowDet}"].Style.Font.Bold = true;
                wsDetalle.Cells[$"{GetColumnLetter(i + 1)}{rowDet}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                wsDetalle.Cells[$"{GetColumnLetter(i + 1)}{rowDet}"].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            }
            
            int dataRowDet = rowDet + 1;
            foreach (DataRow drDet in ordenesDetalle.Rows)
            {
                wsDetalle.Cells[$"A{dataRowDet}"].Value = drDet["Folio"];
                wsDetalle.Cells[$"B{dataRowDet}"].Value = drDet["Servicio"].ToString();
                wsDetalle.Cells[$"C{dataRowDet}"].Value = drDet["Hora"].ToString();
                wsDetalle.Cells[$"D{dataRowDet}"].Value = drDet["Cierre"].ToString();
                wsDetalle.Cells[$"E{dataRowDet}"].Value = drDet["Cliente"].ToString();
                wsDetalle.Cells[$"F{dataRowDet}"].Value = drDet["Total"];
                wsDetalle.Cells[$"F{dataRowDet}"].Style.Numberformat.Format = "$#,##0.00";
                wsDetalle.Cells[$"G{dataRowDet}"].Value = drDet["MetodoPago"].ToString();
                wsDetalle.Cells[$"H{dataRowDet}"].Value = drDet["Nota"].ToString();
                dataRowDet++;
            }
            
            for (int i = 1; i <= 8; i++)
            {
                wsDetalle.Column(i).AutoFit();
            }

            // ============================================================
            // GUARDAR ARCHIVO
            // ============================================================
            FileInfo fileInfo = new FileInfo(rutaArchivo);
            package.SaveAs(fileInfo);
        }

        private static string GetColumnLetter(int column)
        {
            if (column <= 26) return ((char)(64 + column)).ToString();
            return GetColumnLetter((column - 1) / 26) + GetColumnLetter((column - 1) % 26 + 1);
        }
    }
}