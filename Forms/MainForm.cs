// ============================================================
// Forms/MainForm.cs — Lógica de Control de Flujos Totalizada (5 Puntos)
// ============================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TacosElRemolque.Data;
using TacosElRemolque.Logic;
using TacosElRemolque.Models;
using System.Data;
using System.Text; // Para solucionar el error de StringBuilder
using System.Data.SQLite;
namespace TacosElRemolque.Forms
{
    public partial class MainForm : Form
    {
        private readonly DatabaseHelper _db = new();
        private Orden? _ordenActiva = null;
private string _nombreClienteActual = ""; // <--- Agrega esto aquí

        private static string GetConnectionString()
        {
            string dbPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tacos.db");
            return $"Data Source={dbPath};Version=3;";
        }

        // [PUNTO 1] Acumulador interno para retiros parciales de $1,000
        private decimal _acumuladoCajaChica = 0m;
        // ===== SEGUIMIENTO DE IMPRESIONES / RECORDATORIO =====
private readonly Dictionary<int, int> _impresionesPorOrden = new();
private readonly Dictionary<int, DateTime> _primeraImpresionPorOrden = new();
private readonly HashSet<int> _ordenesAvisadas = new();
private System.Windows.Forms.Timer? _timerRecordatorio;
private Label? lblIndicadorImpresiones;
private const int MINUTOS_RECORDATORIO = 20;
private DateTime _diaSeguimiento = DateTime.Today;



 private Form? frmRealPreview = null;
        
        private GroupBox? gbComentarioProducto = null;
private GroupBox? gbNotaGlobal = null;
private GroupBox? gbPlato = null;
private decimal _costoEnvioActual = 0m;
private string _direccionEnvioActual = "";
private CashDrawerHelper? _cashDrawer;
private const int ALT_PLATO = 90;
private const int ALT_EXCEL = 48;
private const int ALT_GB    = 105;
private const int MRG       = 8;
       // ============================================================
// CONTROLES PARA COMENTARIOS - ACTUALIZADO
// ============================================================
private TextBox txtObservacionProducto = null!;
private NumericUpDown nudAsignarPlato = null!;
private Button btnAsignarPlato = null!;
private Button btnQuitarPlato = null!;
private Button btnExportarExcel = null!;
private Button btnAgregarEditarObservacion = null!;
private TextBox txtNotaGlobal = null!;
private Button btnGuardarNotaGlobal = null!;
private Button btnEliminarNotaGlobal = null!;


private TableLayoutPanel? _tlpCaptura = null;





// ============================================================
// CLASE DE CONFIGURACIÓN PARA PANTALLA TÁCTIL
// ============================================================
public static class TouchConfig
{
    // Tamaños mínimos para controles táctiles
    public const int BTN_HEIGHT = 55;
    public const int BTN_WIDTH_MIN = 120;
    public const int COMBO_HEIGHT = 40;
    public const int NUMERIC_HEIGHT = 38;
    public const int TEXTBOX_HEIGHT = 38;
    public const int DGV_ROW_HEIGHT = 40;
    public const int FONT_SIZE = 12;
    public const int FONT_SIZE_BOLD = 14;
    



    
    // Colores (puedes personalizarlos)
    public static readonly Color COLOR_PRIMARY = Color.FromArgb(230, 81, 0);
    public static readonly Color COLOR_SUCCESS = Color.FromArgb(46, 125, 50);
    public static readonly Color COLOR_DANGER = Color.FromArgb(198, 40, 40);
    public static readonly Color COLOR_INFO = Color.FromArgb(21, 101, 192);
    public static readonly Color COLOR_WARNING = Color.FromArgb(237, 108, 2);
}


        // ── Catálogo del menú ─────────────────────────────────────────
        private static readonly Dictionary<string, decimal> MENU = new()
{
    // ===== NUEVOS PRODUCTOS UNIFICADOS =====
    ["Tacos"]              = 16m,  // Maíz/Harina por pieza (orden de 5 = $80); Vapor $10
    ["Gorditas"]           = 22m, // Maíz $22 / Harina $24 por pieza (orden de 5 = $110 / $120)
    ["Empalmes"]           = 40m, // Precio único por pieza
    
    // ===== PRODUCTOS QUE SE MANTIENEN =====
    ["Quesadillas Estilo México"]  = 65m,
    ["Café"]                       = 20m,
    ["Frutsi"]                     = 12m,
    ["Bebida 600ml"]               = 30m,
    ["Coca Cola 2.5L"]             = 60m,
    ["Coca Cola 355ml Vidrio"]     = 22m,
    ["Coca Cola 500ml Vidrio"]     = 25m,
    ["Jugo del Valle 355ml"]       = 20m,
    ["Coca Cola 600ml Desechable"] = 30m,
    ["Agua"]                       = 20m,
    ["Cargo por Envío"]            = 0m,
     ["Otros"]                     = 0m
};

// Productos que permiten múltiples guisos
private static readonly HashSet<string> PRODUCTOS_MULTI_GUISO = new()
{
    "Quesadillas Estilo México"
};

private void EjecutarEnUI(Action accion)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(accion);
            }
            else
            {
                accion();
            }
        }
        private static readonly HashSet<string> REQUIEREN_GUISO = new()
{
    "Tacos", "Gorditas", "Empalmes", "Quesadillas Estilo México"
};

        private static readonly Dictionary<string, string[]> MASAS_PERMITIDAS = new()
{
    ["Tacos"]                    = new[] { "Vapor", "Maíz", "Harina" },
    ["Gorditas"]                 = new[] { "Harina", "Maíz" },
    ["Empalmes"]                 = new[] { "Maíz" },
    ["Quesadillas Estilo México"] = new[] { "Harina", "Maíz" },
};

        private static readonly string[] GUISOS = {
    "Asado", "Papa", "Frijol", "Picadillo", "Deshebrada",
    "Chicharrón", "R/Queso", "Hvo/Salsa", "F/Queso", "Queso", "S/Mexicana",
    "SURTIDA"
};

        // ── Constructor ───────────────────────────────────────────────
    public MainForm()
{
    try 
    {
        InitializeComponent();
        _db.InicializarTablaImpresiones();
CargarImpresionesDelDia();

        // ✅ PARA QUE SE ADAPTE A LA PANTALLA
         _cashDrawer = new CashDrawerHelper("COM1", 9600);  // Cambiar COM1 si es necesario
        this.WindowState = FormWindowState.Maximized;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.MinimumSize = new Size(800, 600);
        
        // ✅ CONFIGURACIÓN DEL SISTEMA
        ConfigurarDataGridView();
        CargarCatalogos();
        ConfigurarPanelCapturaRapida();
        ConfigurarControlesPlato();
        ConfigurarBotonExcel();
        ConfigurarControlesDeComentarios();
        SuscribirEventos();
        RefrescarEstadoMesas();
        ConfigurarEventosPopup();
        ConfigurarIndicadorImpresiones();

            }
            catch (Exception ex)
    {
        MessageBox.Show("Error al iniciar el sistema: " + ex.Message, "Error Crítico");
        Application.Exit();
    }
}


private void AjustarControles()
{
    if (dgvTicket != null)
    {
        int anchoTicket = Math.Max(400, this.ClientSize.Width - 450 - 20);
        int altoTicket  = Math.Max(200, this.ClientSize.Height - 380);
        dgvTicket.Size  = new Size(anchoTicket, altoTicket);
    }
    ConfigurarPosiciones(); // ← posiciona con el tamaño real del panel
     PosicionarIndicadorImpresiones(); 
}

protected override void OnShown(EventArgs e)
{
    base.OnShown(e);
    AjustarControles(); // ← primer llamado con tamaño real garantizado
}

protected override void OnResize(EventArgs e)
{
    base.OnResize(e);
    AjustarControles();
}


private void DiagnosticarGuisos()
{
    if (_ordenActiva == null)
    {
        MessageBox.Show("No hay orden activa.", "Diagnóstico");
        return;
    }

    string mensaje = "=== DIAGNÓSTICO DE GUISOS ===\n\n";
    mensaje += $"Total de detalles: {_ordenActiva.Detalles.Count}\n\n";

    foreach (var d in _ordenActiva.Detalles.OrderBy(d => d.IdDetalle))
    {
        string tipo = d.ProductoNombre.StartsWith("└>") ? "  └> GUISO" : "PRODUCTO";
        mensaje += $"{tipo,-15} | ID: {d.IdDetalle,-3} | ";
        mensaje += $"PadreId: {d.ProductoPadreId?.ToString() ?? "NULL",-4} | ";
        mensaje += $"Grupo: {d.GrupoPlato?.ToString() ?? "NULL",-4} | ";
        mensaje += $"Nombre: {d.ProductoNombre}\n";
    }

    MessageBox.Show(mensaje, "Diagnóstico de Guisos");
}
        private void ConfigurarDataGridView()
{
    dgvTicket.Columns.Clear();
    dgvTicket.Columns.Add(new DataGridViewTextBoxColumn { Name = "IdDetalle", Visible = false });
    dgvTicket.Columns.Add(new DataGridViewTextBoxColumn { Name = "Descripcion", HeaderText = "Producto", FillWeight = 50 });
    dgvTicket.Columns.Add(new DataGridViewTextBoxColumn { Name = "Cantidad", HeaderText = "Cant.", FillWeight = 10 });
    dgvTicket.Columns.Add(new DataGridViewTextBoxColumn { Name = "PrecioUnit", HeaderText = "P/U", FillWeight = 20, DefaultCellStyle = { Format = "C2" } });
    dgvTicket.Columns.Add(new DataGridViewTextBoxColumn { Name = "Subtotal", HeaderText = "Subtotal", FillWeight = 20, DefaultCellStyle = { Format = "C2" } });
    
    // ✅ NUEVA COLUMNA: Número de Plato
    var colPlato = new DataGridViewTextBoxColumn 
    { 
        Name = "Plato", 
        HeaderText = "Plato #", 
        Width = 50,
        DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
    };
    dgvTicket.Columns.Add(colPlato);
}

        private void CargarCatalogos()
        {
            cboProducto.Items.Clear();
            foreach (var p in MENU.Keys.Where(k => k != "Cargo por Envío"))
                cboProducto.Items.Add(p);

            cboGuiso.Items.Clear();
            foreach (var g in GUISOS)
                cboGuiso.Items.Add(g);
        }

        private void ConfigurarPanelCapturaRapida()
        {
            // PROTECCIÓN: Si el control aún no existe, nos salimos antes de que el programa truene
    if (cboProductoRapido == null) return;

    // Ahora sí, hacemos tu lógica original con seguridad
    if (cboProductoRapido.Items.Count == 0)
    {
        cboProductoRapido.Items.Clear();
        cboProductoRapido.Items.AddRange(new string[] {
            "Gordita Individual",
            "Empalmes",
            "Taco Individual Maíz",
            "Taco Individual Harina",
            "Quesadillas Estilo México",
            "Coca Cola 355ml Vidrio",
            "Bebida 600ml"
                });
            }
            nudCantidadRapida.Value = 1;
            nudCantidadRapida.Minimum = 1;
        }
private void ConfigurarControlesDeComentarios()
{
    gbComentarioProducto = new GroupBox
    {
        Text = "📝 Comentario",
        Font = new Font("Segoe UI", 8, FontStyle.Bold),
        BackColor = Color.LightYellow
    };

    txtObservacionProducto = new TextBox
    {
        Font = new Font("Segoe UI", 9),
        PlaceholderText = "Ej: Sin chile, Dorados..."
    };
    txtObservacionProducto.KeyDown += (s, e) => {
        if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; BtnAgregarEditarObservacion_Click(s, e); }
    };

    btnAgregarEditarObservacion = new Button
    {
        Text = "💬 Agregar/Editar",
        BackColor = Color.FromArgb(255, 200, 0), FlatStyle = FlatStyle.Flat,
        Font = new Font("Segoe UI", 8, FontStyle.Bold), Cursor = Cursors.Hand
    };
    btnAgregarEditarObservacion.Click += BtnAgregarEditarObservacion_Click;
    gbComentarioProducto.Controls.AddRange(new Control[] { txtObservacionProducto, btnAgregarEditarObservacion });

    gbNotaGlobal = new GroupBox
    {
        Text = "📌 Nota general",
        Font = new Font("Segoe UI", 8, FontStyle.Bold),
        BackColor = Color.LightBlue
    };

    txtNotaGlobal = new TextBox
    {
        Font = new Font("Segoe UI", 9),
        PlaceholderText = "Nota para todo el ticket..."
    };
    txtNotaGlobal.KeyDown += (s, e) => {
        if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; BtnGuardarNotaGlobal_Click(s, e); }
    };

    btnGuardarNotaGlobal = new Button
    {
        Text = "💾 Guardar",
        BackColor = Color.FromArgb(100, 200, 255), FlatStyle = FlatStyle.Flat,
        Font = new Font("Segoe UI", 8, FontStyle.Bold), Cursor = Cursors.Hand
    };
    btnGuardarNotaGlobal.Click += BtnGuardarNotaGlobal_Click;

    btnEliminarNotaGlobal = new Button
    {
        Text = "🗑️ Eliminar",
        BackColor = Color.FromArgb(255, 100, 100), ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8, FontStyle.Bold),
        Cursor = Cursors.Hand
    };
    btnEliminarNotaGlobal.Click += BtnEliminarNotaGlobal_Click;
    gbNotaGlobal.Controls.AddRange(new Control[] { txtNotaGlobal, btnGuardarNotaGlobal, btnEliminarNotaGlobal });

    _tlpCaptura!.Controls.AddRange(new Control[] { gbComentarioProducto, gbNotaGlobal });
    gbComentarioProducto.BringToFront();
    gbNotaGlobal.BringToFront();

    var tbl = _tlpCaptura!;
tbl.Controls.Add(gbComentarioProducto, 0, 5);
tbl.SetColumnSpan(gbComentarioProducto, 1);
tbl.RowStyles[5] = new RowStyle(SizeType.Absolute, 115);
tbl.Controls.Add(gbNotaGlobal, 0, 6);
tbl.SetColumnSpan(gbNotaGlobal, 1);
tbl.RowStyles[6] = new RowStyle(SizeType.Absolute, 130);
}



private void ConfigurarPosiciones()
{
    if (_tlpCaptura == null) return;
    var tbl = _tlpCaptura;
    int w = tbl.Width - tbl.Padding.Horizontal;

    if (gbPlato != null)
    {
        gbPlato.Dock = DockStyle.Fill;
        nudAsignarPlato.Location = new Point(58, 24);
        nudAsignarPlato.Size     = new Size(52, 36);
        nudAsignarPlato.Font     = new Font("Segoe UI", 13, FontStyle.Bold);

        int wBtnPlato = (w - 120) / 2;
        btnAsignarPlato.Location = new Point(120, 22);
        btnAsignarPlato.Size     = new Size(wBtnPlato, 48);
        btnAsignarPlato.Font     = new Font("Segoe UI", 10, FontStyle.Bold);

        btnQuitarPlato.Location  = new Point(120 + wBtnPlato + 4, 22);
        btnQuitarPlato.Size      = new Size(wBtnPlato, 48);
        btnQuitarPlato.Font      = new Font("Segoe UI", 10, FontStyle.Bold);
    }

    if (btnExportarExcel != null)
    {
        btnExportarExcel.Dock   = DockStyle.None;
        btnExportarExcel.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        btnExportarExcel.Size   = new Size(w - 4, 48);
        btnExportarExcel.Font   = new Font("Segoe UI", 11, FontStyle.Bold);
    }

    if (gbComentarioProducto != null)
    {
        gbComentarioProducto.Dock = DockStyle.Fill;
        txtObservacionProducto.Location = new Point(4, 22);
        txtObservacionProducto.Size     = new Size(w - 8, 30);
        txtObservacionProducto.Font     = new Font("Segoe UI", 11);
        btnAgregarEditarObservacion.Location = new Point(4, 58);
        btnAgregarEditarObservacion.Size     = new Size(w - 8, 38);
        btnAgregarEditarObservacion.Font     = new Font("Segoe UI", 10, FontStyle.Bold);
    }

    if (gbNotaGlobal != null)
    {
        gbNotaGlobal.Dock = DockStyle.Fill;
        txtNotaGlobal.Location = new Point(4, 20);
        txtNotaGlobal.Size     = new Size(w - 8, 30);
        txtNotaGlobal.Font     = new Font("Segoe UI", 11);

        int wBtnNota = (w - 12) / 2;
        btnGuardarNotaGlobal.Location  = new Point(4, 54);
        btnGuardarNotaGlobal.Size      = new Size(wBtnNota, 42);
        btnGuardarNotaGlobal.Font      = new Font("Segoe UI", 10, FontStyle.Bold);
        btnEliminarNotaGlobal.Location = new Point(4 + wBtnNota + 4, 54);
        btnEliminarNotaGlobal.Size     = new Size(wBtnNota, 42);
        btnEliminarNotaGlobal.Font     = new Font("Segoe UI", 10, FontStyle.Bold);
    }
}

private void BtnAgregarEditarObservacion_Click(object? sender, EventArgs e)
{
    if (_ordenActiva == null)
    {
        MessageBox.Show("⚠️ Primero selecciona una mesa o servicio.", "Aviso");
        return;
    }

    if (string.IsNullOrWhiteSpace(txtObservacionProducto.Text))
    {
        MessageBox.Show("✏️ Escribe un comentario primero.", "Aviso");
        return;
    }

    if (dgvTicket.SelectedRows.Count == 0)
    {
        MessageBox.Show("📌 Selecciona un producto o guiso del ticket.", "Aviso");
        return;
    }

    DataGridViewRow row = dgvTicket.SelectedRows[0];
    string comentario = txtObservacionProducto.Text.Trim();

    // ✅ Verificar si la fila seleccionada es un guiso (empieza con "  └>" o tiene color de fondo)
    bool esGuiso = false;
    string? descripcion = row.Cells["Descripcion"]?.Value?.ToString() ?? "";
    
    // Detectar guiso por el prefijo "  └>" o por el color de fondo
    if (descripcion.StartsWith("  └>") || 
        descripcion.StartsWith("  ") || 
        (row.DefaultCellStyle.BackColor == Color.FromArgb(240, 240, 255) && !string.IsNullOrEmpty(descripcion)))
    {
        esGuiso = true;
    }

    // ✅ Obtener el IdDetalle de la fila seleccionada
    int? idDetalle = null;
    if (row.Cells["IdDetalle"]?.Value != null)
    {
        idDetalle = Convert.ToInt32(row.Cells["IdDetalle"].Value);
    }

    if (idDetalle == null || idDetalle == 0)
    {
        MessageBox.Show("⚠️ No se pudo identificar el elemento seleccionado.", "Error");
        return;
    }

    // ✅ Buscar el detalle en la orden activa
    var detalle = _ordenActiva.Detalles.FirstOrDefault(d => d.IdDetalle == idDetalle);
    if (detalle == null)
    {
        MessageBox.Show("⚠️ No se encontró el elemento en la orden.", "Error");
        return;
    }

    // ✅ GUARDAR SEGÚN SEA PRODUCTO O GUISO
    if (esGuiso)
    {
        // Guardar como observación del guiso
        _db.ActualizarObservacionGuiso(idDetalle.Value, comentario);
        detalle.ObservacionGuiso = comentario;
        MessageBox.Show("✅ Comentario agregado al guiso.", "Éxito");
    }
    else
    {
        // Guardar como observación del producto
        _db.ActualizarObservacion(idDetalle.Value, comentario);
        detalle.Observacion = comentario;
        MessageBox.Show("✅ Comentario agregado al producto.", "Éxito");
    }

    // Recargar la orden y refrescar
    _ordenActiva.Detalles = _db.ObtenerDetallesDeOrden(_ordenActiva.IdOrden);
    RefrescarTicket();
    txtObservacionProducto.Clear();
}
private void ConfigurarBotonExcel()
{
    btnExportarExcel = new Button
    {
        Text = "📊 Exportar Excel",
        BackColor = Color.FromArgb(0, 150, 0), ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold),
        Cursor = Cursors.Hand
    };
    btnExportarExcel.Click += BtnExportarExcel_Click;
    _tlpCaptura!.Controls.Add(btnExportarExcel);
    btnExportarExcel.BringToFront();

    var tbl = _tlpCaptura!;
tbl.Controls.Add(btnExportarExcel, 0, 4);
tbl.RowStyles[4] = new RowStyle(SizeType.Absolute, 56);
tbl.SetColumnSpan(btnExportarExcel, 2);

}
private void BtnExportarExcel_Click(object? sender, EventArgs e)
{
    try
    {
        // Obtener datos
        DateTime fecha = DateTime.Today;
        var (totalComidas, totalBebidas, totalEnvios) = ObtenerDesgloseVentas(fecha);
        var (totalEfectivo, totalTarjeta, totalTransferencia, totalOtros) = _db.ObtenerVentasPorMetodoPago(fecha);
        var (totalNeto, numOrdenes, totalDescuentos) = _db.ObtenerVentasDelDia(fecha);
        
        decimal totalGeneral = totalComidas + totalBebidas + totalEnvios;
        
        DataTable ordenesDetalle = _db.ObtenerDetalleCompletoVentas(fecha);
        DataTable productosTop = _db.ObtenerProductosMasVendidos(fecha);
        DataTable guisosTop = _db.ObtenerGuisosMasVendidos(fecha);

        // Seleccionar dónde guardar
        using var sfd = new SaveFileDialog
        {
            Title = "Guardar Reporte Excel",
            Filter = "Archivo Excel|*.xlsx",
            FileName = $"Reporte_Ventas_{fecha:yyyyMMdd}.xlsx"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            ExcelExporter.ExportarReporteDiario(
                fecha,
                totalComidas,
                totalBebidas,
                totalEnvios,
                totalGeneral,
                totalEfectivo,
                totalTarjeta,
                totalTransferencia,
                totalOtros,
                numOrdenes,
                totalDescuentos,
                ordenesDetalle,
                productosTop,
                guisosTop,
                sfd.FileName
            );

            MessageBox.Show($"✅ Reporte exportado correctamente.\n\n📁 {sfd.FileName}", 
                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show($"❌ Error al exportar: {ex.Message}", 
            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

private (decimal Comidas, decimal Bebidas, decimal Envios) ObtenerDesgloseVentas(DateTime fecha)
{
    decimal comidas = 0m, bebidas = 0m, envios = 0m;
    
    var ordenes = _db.ObtenerHistorialCompletoVentas(fecha);
    foreach (var ord in ordenes)
    {
        var detalles = _db.ObtenerDetallesDeOrden(ord.IdOrden);
        foreach (var d in detalles)
        {
            string prod = d.ProductoNombre.ToLower();
            if (prod.Contains("cargo por envío"))
                envios += d.Subtotal;
            else if (prod.Contains("café") || prod.Contains("frutsi") || prod.Contains("bebida") || 
                     prod.Contains("cola") || prod.Contains("jugo") || prod.Contains("600ml") || 
                     prod.Contains("2.5l") || prod.Contains("355ml") || prod.Contains("500ml"))
                bebidas += d.Subtotal;
            else
                comidas += d.Subtotal;
        }
    }
    return (comidas, bebidas, envios);
}

        private void SuscribirEventos()
        {
            
            // --- Lógica original corregida con seguridad ---

    // 1. Suscripción a lista de mesas (Protección contra lista vacía o nula)
    if (btnMesas != null)
    {
        foreach (var btn in btnMesas)
        {
            if (btn != null) btn.Click += BtnMesa_Click;
        }
    }

    // 2. Servicios especiales
    if (btnParaLlevar != null) btnParaLlevar.Click += BtnServicioEspecial_Click;
    if (btnDomicilio != null) btnDomicilio.Click += BtnServicioEspecial_Click;

    // 3. Controles de captura de producto
    if (cboProducto != null) cboProducto.SelectedIndexChanged += CboProducto_CambioSeleccion;
    if (cboMasa != null) cboMasa.SelectedIndexChanged += CboMasa_CambioSeleccion;
    if (nudCantidad != null) nudCantidad.ValueChanged += (s, e) => ActualizarPrecioPreview();
    if (btnAgregarProducto != null) btnAgregarProducto.Click += BtnAgregarProducto_Click;

    // 4. Acciones de tickets y caja
    if (btnEliminarLinea != null) btnEliminarLinea.Click += BtnEliminarLinea_Click;
    if (btnImprimirPreTicket != null) btnImprimirPreTicket.Click += BtnImprimirPreTicket_Click;
    if (btnCobrar != null) btnCobrar.Click += BtnCobrar_Click;
    if (btnCorteDeCaja != null) btnCorteDeCaja.Click += BtnCorteDeCaja_Click;

    // 5. Panel de Captura Rápida (Izquierdo)
    if (cboProductoRapido != null) cboProductoRapido.SelectedIndexChanged += CboProductoRapido_CambioSeleccion;
    if (btnAgregarRapido != null) btnAgregarRapido.Click += BtnAgregarRapido_Click;

    // 6. Evento de navegación
    if (lblTituloMesas != null)
    {
        lblTituloMesas.Cursor = Cursors.Hand;
        lblTituloMesas.Click += (s, e) => MostrarSeccionPedidos();
    }

// ✅ NUEVO: Evento de doble click en DataGridView
if (dgvTicket != null)
{
    dgvTicket.CellDoubleClick += DgvTicket_CellDoubleClick;
}

        }


private void DgvTicket_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
{
    if (_ordenActiva == null || e.RowIndex < 0) return;

    object? idDetalleObj = dgvTicket.Rows[e.RowIndex].Cells["IdDetalle"].Value;
    if (idDetalleObj == null || idDetalleObj is DBNull) return;

    int idDetalle = Convert.ToInt32(idDetalleObj);
    
    // Buscar el detalle en la orden
    var detalle = _ordenActiva.Detalles.FirstOrDefault(d => d.IdDetalle == idDetalle);
    if (detalle == null) return;

    // ✅ ABRIR DIÁLOGO DE EDICIÓN
    EditarDetalle(detalle);
}

private void EditarDetalle(DetalleOrden detalleOriginal)
{
    if (_ordenActiva == null) return;

    // ✅ OBTENER PRODUCTO BASE (primera línea antes del salto)
    string[] lineas = detalleOriginal.ProductoNombre.Split('\n');
    string productoBase = lineas[0].Trim();

    // Determinar tipo de producto
    string tipoProducto = "Unitario";
    
    if (productoBase == "Tacos") tipoProducto = "Tacos";
    else if (productoBase == "Gorditas") tipoProducto = "Gorditas";
    else if (productoBase == "Empalmes") tipoProducto = "Empalmes";
    else if (productoBase == "Quesadillas Estilo México") tipoProducto = "Quesadillas";

    // ✅ FLUJO SEGÚN EL TIPO
    if (tipoProducto == "Tacos" || tipoProducto == "Gorditas" || tipoProducto == "Empalmes")
    {
        EditarProductoConGuisos(detalleOriginal, tipoProducto);
    }
    else if (tipoProducto == "Quesadillas")
    {
        EditarQuesadillas(detalleOriginal);
    }
    // Para productos unitarios, no permitir edición (bebidas, etc.)
}

private void EditarProductoConGuisos(DetalleOrden detalleOriginal, string tipoProducto)
{
     if (_ordenActiva == null) return; // ← agrega esto

    // ✅ PASO 1: Seleccionar masa
    string? masaSeleccionada = null;

    if (tipoProducto == "Tacos")
    {
        string[] masas = { "Vapor", "Maíz", "Harina" };
        masaSeleccionada = PopupSelector.Mostrar("Editar: Seleccionar Tipo de Masa", masas, detalleOriginal.TipoMasa);
        if (string.IsNullOrEmpty(masaSeleccionada)) return;
    }
    else if (tipoProducto == "Gorditas")
    {
        string[] masas = { "Harina", "Maíz" };
        masaSeleccionada = PopupSelector.Mostrar("Editar: Seleccionar Tipo de Masa", masas, detalleOriginal.TipoMasa);
        if (string.IsNullOrEmpty(masaSeleccionada)) return;
    }
    else if (tipoProducto == "Empalmes")
    {
        masaSeleccionada = "Maíz";
    }

    // ✅ PASO 2: Seleccionar guisos
    using (Form frmGuisosEdit = new Form())
    {
        frmGuisosEdit.Text = $"Editar {tipoProducto}";
        frmGuisosEdit.Size = new Size(700, 850);
        frmGuisosEdit.StartPosition = FormStartPosition.CenterParent;
        frmGuisosEdit.FormBorderStyle = FormBorderStyle.Sizable;
        frmGuisosEdit.AutoScroll = true;

        Label lblInfo = new Label
        {
            Text = $"Tipo: {masaSeleccionada} | Editar guisos:",
            Top = 15,
            Left = 20,
            Width = 500,
            Font = new Font("Segoe UI", 12f, FontStyle.Bold)
        };
        frmGuisosEdit.Controls.Add(lblInfo);

        int topOffset = 65;
        Dictionary<string, NumericUpDown> controlesNumericos = new();

        // ✅ EXTRAER GUISOS ACTUALES DEL DETALLE
        Dictionary<string, int> guisosActuales = new();
        string[] lineas = detalleOriginal.ProductoNombre.Split('\n');
        for (int i = 1; i < lineas.Length; i++)
        {
            string guisoLinea = lineas[i].Trim();
            if (!string.IsNullOrEmpty(guisoLinea) && guisoLinea.Contains("(") && guisoLinea.Contains("pzas"))
            {
                // Extraer cantidad
                int start = guisoLinea.IndexOf("(") + 1;
                int end = guisoLinea.IndexOf(" pzas");
                if (start > 0 && end > start && int.TryParse(guisoLinea.Substring(start, end - start), out int cant))
                {
                    string guisoNombre = guisoLinea.Substring(0, guisoLinea.IndexOf("(")).Trim();
                    guisosActuales[guisoNombre] = cant;
                }
            }
        }

        // Crear controles para cada guiso
        foreach (var guiso in GUISOS)
        {
            Label lblG = new Label
            {
                Text = guiso,
                Top = topOffset,
                Left = 25,
                Width = 230,
                Height = 48,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            NumericUpDown nudG = new NumericUpDown
            {
                Top = topOffset,
                Left = 260,
                Width = 70,
                Height = 48,
                Minimum = 0,
                Maximum = 99,
                Value = guisosActuales.ContainsKey(guiso) ? guisosActuales[guiso] : 0,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Center,
                BorderStyle = BorderStyle.FixedSingle
            };

            Button btnMas = new Button
            {
                Text = "➕",
                Top = topOffset,
                Left = 335,
                Width = 60,
                Height = 48,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnMas.FlatAppearance.BorderSize = 0;
            btnMas.Click += (s, ev) => { if (nudG.Value < nudG.Maximum) nudG.Value += 1; };

            Button btnMenos = new Button
            {
                Text = "➖",
                Top = topOffset,
                Left = 400,
                Width = 60,
                Height = 48,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                BackColor = Color.FromArgb(198, 40, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnMenos.FlatAppearance.BorderSize = 0;
            btnMenos.Click += (s, ev) => { if (nudG.Value > nudG.Minimum) nudG.Value -= 1; };

            frmGuisosEdit.Controls.Add(lblG);
            frmGuisosEdit.Controls.Add(nudG);
            frmGuisosEdit.Controls.Add(btnMas);
            frmGuisosEdit.Controls.Add(btnMenos);
            controlesNumericos[guiso] = nudG;

            topOffset += 60;
        }

        Label lblTotalPiezas = new Label
        {
            Text = "Total piezas: 0",
            Top = topOffset + 10,
            Left = 25,
            Width = 250,
            Height = 35,
            ForeColor = Color.Blue,
            Font = new Font("Segoe UI", 14f, FontStyle.Bold)
        };
        frmGuisosEdit.Controls.Add(lblTotalPiezas);

        foreach (var kvp in controlesNumericos)
        {
            kvp.Value.ValueChanged += (s, ev) => {
                int suma = controlesNumericos.Values.Sum(n => (int)n.Value);
                lblTotalPiezas.Text = $"Total piezas: {suma}";
            };
        }

        Button btnOk = new Button
        {
            Text = "✅ GUARDAR CAMBIOS",
            Top = topOffset + 60,
            Left = 270,
            Width = 200,
            Height = 60,
            BackColor = Color.Orange,
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            FlatStyle = FlatStyle.Flat
        };
        btnOk.FlatAppearance.BorderSize = 0;
        btnOk.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 130, 50);
        btnOk.Click += (s, ev) => {
            int sumaTotal = controlesNumericos.Values.Sum(n => (int)n.Value);
            if (sumaTotal == 0)
            {
                MessageBox.Show("Debes seleccionar al menos una pieza.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var guisosSeleccionados = controlesNumericos
                .Where(x => x.Value.Value > 0)
                .ToDictionary(x => x.Key, x => (int)x.Value.Value);

            // ✅ ACTUALIZAR EN LA BASE DE DATOS
            string nombreActualizado = tipoProducto;
            if (!string.IsNullOrEmpty(masaSeleccionada))
                nombreActualizado += $"\n({masaSeleccionada})";

            foreach (var guiso in guisosSeleccionados)
            {
                nombreActualizado += $"\n{guiso.Key} ({guiso.Value} pzas)";
            }

            // Recalcular precio
            decimal precioPorPieza = tipoProducto == "Tacos"
                ? (masaSeleccionada == "Vapor" ? 10m : 16m)
                : tipoProducto == "Gorditas" ? (masaSeleccionada == "Harina" ? 24m : 22m) : 40m;

            decimal nuevoSubtotal = precioPorPieza * sumaTotal;

            // ✅ ACTUALIZAR EN BD
using var conn = new SQLiteConnection(_db._connectionString);
            conn.Open();
            string sql = @"UPDATE Detalle_Orden 
                          SET producto_nombre = @nombre, 
                              cantidad = @cant,
                              precio_unitario = @precio,
                              subtotal = @subtotal
                          WHERE id_detalle = @id;";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nombre", nombreActualizado);
            cmd.Parameters.AddWithValue("@cant", sumaTotal);
            cmd.Parameters.AddWithValue("@precio", precioPorPieza);
            cmd.Parameters.AddWithValue("@subtotal", nuevoSubtotal);
            cmd.Parameters.AddWithValue("@id", detalleOriginal.IdDetalle);
            cmd.ExecuteNonQuery();

            _ordenActiva.Detalles = _db.ObtenerDetallesDeOrden(_ordenActiva.IdOrden);
            RefrescarTicket();
            frmGuisosEdit.DialogResult = DialogResult.OK;
        };
        frmGuisosEdit.Controls.Add(btnOk);

        Button btnCancel = new Button
        {
            Text = "❌ CANCELAR",
            Top = topOffset + 60,
            Left = 140,
            Width = 120,
            Height = 60,
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 200, 200);
        btnCancel.Click += (s, ev) => { frmGuisosEdit.DialogResult = DialogResult.Cancel; };
        frmGuisosEdit.Controls.Add(btnCancel);

        frmGuisosEdit.ShowDialog();
    }
}

private void EditarQuesadillas(DetalleOrden detalleOriginal)
{
    // Similar a EditarProductoConGuisos pero adaptado para quesadillas
    // Por ahora, mantener la lógica simple
    MessageBox.Show("Edición de quesadillas aún no implementada.\nElimina y crea una nueva.", "Aviso");
}


// ====================================================================
// ¡AQUÍ TOTALMENTE AFUERA PEGAS EL BLOQUE DE LA BITÁCORA DETALLADA!
// ====================================================================
private void MostrarHistorialDetalladoDelDia()
{
    try
    {
        DataTable dtOrdenes = _db.ObtenerHistorialDelDia();

        if (dtOrdenes == null || dtOrdenes.Rows.Count == 0)
        {
            MessageBox.Show("No hay órdenes registradas hoy.", "Bitácora",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Form frmHistorial = new Form
        {
            Text = "Bitácora General - Pedidos y Notas del Día",
            Size = new Size(1100, 650),
            StartPosition = FormStartPosition.CenterScreen,
            MinimizeBox = false,
            FormBorderStyle = FormBorderStyle.FixedDialog
        };

        SplitContainer split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 500 };
        frmHistorial.Controls.Add(split);

        GroupBox gbOrdenes = new GroupBox
        {
            Text = $"Órdenes Registradas Hoy ({dtOrdenes.Rows.Count})",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        // ✅ DECLARAR dgvMaster AQUÍ
        DataGridView dgvMaster = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            BackgroundColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Regular),
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        gbOrdenes.Controls.Add(dgvMaster);
        split.Panel1.Controls.Add(gbOrdenes);

        TableLayoutPanel tlRight = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2
        };
        tlRight.RowStyles.Add(new RowStyle(SizeType.Percent, 88f));
        tlRight.RowStyles.Add(new RowStyle(SizeType.Percent, 12f));

        GroupBox gbDetalles = new GroupBox
        {
            Text = "Artículos Incluidos en la Nota",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        DataGridView dgvDetail = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            ReadOnly = true,
            BackgroundColor = Color.White,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Font = new Font("Segoe UI", 10, FontStyle.Regular)
        };
        gbDetalles.Controls.Add(dgvDetail);
        tlRight.Controls.Add(gbDetalles, 0, 0);

        Button btnReimprimir = new Button
        {
            Text = "🖨️ Reimprimir Ticket de esta Nota",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(0, 122, 204),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        tlRight.Controls.Add(btnReimprimir, 0, 1);

        // ✅ CREAR BOTÓN ELIMINAR EN LA PARTE INFERIOR IZQUIERDA
        Panel pnlAccionesHistorial = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 60,
            BackColor = Color.White,
            Padding = new Padding(10, 8, 10, 8)
        };

        Button btnEliminar = new Button
        {
            Text = "🗑️ ELIMINAR ORDEN SELECCIONADA",
            Dock = DockStyle.Left,
            Width = 220,
            Height = 44,
            BackColor = Color.FromArgb(200, 50, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0)
        };
        btnEliminar.FlatAppearance.BorderSize = 0;
        btnEliminar.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 70, 70);
        btnEliminar.FlatAppearance.MouseDownBackColor = Color.FromArgb(160, 30, 30);

        // ✅ EVENTO DEL BOTÓN ELIMINAR (usando dgvMaster capturado)
        btnEliminar.Click += (s, ev) => {
            if (dgvMaster.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una orden para eliminar.", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvMaster.SelectedRows[0].Cells["Folio"] == null || 
                dgvMaster.SelectedRows[0].Cells["Folio"].Value == DBNull.Value)
            {
                MessageBox.Show("No se pudo identificar la orden seleccionada.", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int folio = Convert.ToInt32(dgvMaster.CurrentRow.Cells["Folio"].Value);
int idOrden = _db.ObtenerIdOrdenPorFolio(folio);
if (idOrden == 0)
{
    MessageBox.Show("No se encontró la orden.", "Error");
    return;
}
            string mesa = dgvMaster.SelectedRows[0].Cells["Mesa / Servicio"].Value?.ToString() ?? "";
            string total = dgvMaster.SelectedRows[0].Cells["Total ($)"].Value?.ToString() ?? "";

            DialogResult confirm = MessageBox.Show(
                $"⚠️ ¿ELIMINAR ORDEN #{idOrden}?\n\n" +
                $"🪑 {mesa}\n" +
                $"💰 {total}\n\n" +
                "¡Esta acción NO se puede deshacer!",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                if (_db.EliminarOrdenCompleta(idOrden))
                {
                    MessageBox.Show($"✅ Orden #{idOrden} eliminada correctamente.", "Éxito", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Recargar la bitácora
                    frmHistorial.Close();
                    MostrarHistorialDetalladoDelDia();
                }
                else
                {
                    MessageBox.Show($"❌ Error al eliminar la orden #{idOrden}.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        };

        pnlAccionesHistorial.Controls.Add(btnEliminar);

        // ✅ También agregar botón "Cerrar" a la derecha
        Button btnCerrarHistorial = new Button
        {
            Text = "❌ CERRAR",
            Dock = DockStyle.Right,
            Width = 100,
            Height = 44,
            BackColor = Color.FromArgb(180, 180, 180),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnCerrarHistorial.FlatAppearance.BorderSize = 0;
        btnCerrarHistorial.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 200, 200);
        btnCerrarHistorial.Click += (s, ev) => { frmHistorial.Close(); };
        pnlAccionesHistorial.Controls.Add(btnCerrarHistorial);

        frmHistorial.Controls.Add(pnlAccionesHistorial);

        split.Panel2.Controls.Add(tlRight);

        dtOrdenes.DefaultView.Sort = "Folio ASC";
        dgvMaster.DataSource = dtOrdenes.DefaultView;

        dgvMaster.SelectionChanged += (s, e) =>
        {
            try
            {
                if (dgvMaster.CurrentRow != null &&
                    dgvMaster.CurrentRow.Cells["Folio"] != null &&
                    dgvMaster.CurrentRow.Cells["Folio"].Value != DBNull.Value)
                {
                    int folio = Convert.ToInt32(dgvMaster.CurrentRow.Cells["Folio"].Value);
                    int idOrden = _db.ObtenerIdOrdenPorFolio(folio);
                    if (idOrden == 0) return;

                    DataTable dtDetalles = _db.ObtenerDetallesEspecificosDeOrden(idOrden);
                    dgvDetail.DataSource = dtDetalles;

                    if (dgvDetail.Columns != null && dgvDetail.Columns.Contains("IdDetalle"))
                        dgvDetail.Columns["IdDetalle"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en selección: {ex.Message}");
            }
        };

        btnReimprimir.Click += (s, e) => 
        {
            if (dgvMaster.CurrentRow != null && dgvMaster.CurrentRow.Cells["Folio"].Value != DBNull.Value)
            {
                try
                {
                    int folio = Convert.ToInt32(dgvMaster.CurrentRow.Cells["Folio"].Value);
                    int idOrden = _db.ObtenerIdOrdenPorFolio(folio);
                    if (idOrden == 0)
                    {
                        MessageBox.Show("No se encontró la orden.", "Error");
                        return;
                    }
                    
                    Orden ordenReimpresion = new Orden
                    {
                        IdOrden = idOrden,
                        NumeroMesa = dgvMaster.CurrentRow.Cells["Mesa / Servicio"].Value?.ToString() ?? "",
                        HoraApertura = DateTime.Now,
                        Detalles = _db.ObtenerDetallesDeOrden(idOrden)
                    };
                    
                    string metodoPago = _db.ObtenerMetodoPagoDeOrden(idOrden);
                    if (string.IsNullOrWhiteSpace(metodoPago) || metodoPago.ToUpper() == "PAGADA")
                        metodoPago = "EFECTIVO";
                    



                    
                    // ✅ NUEVO: recuperar monto recibido y cambio guardados
            // ✅ recuperar los 5 valores guardados (incluye desglose)
    var (montoRecibido, cambio, montoEfectivo, montoTarjeta, montoTransferencia) =
        _db.ObtenerPagoDetalladoDeOrden(idOrden);
    
    var resultado = PromoCalculator.CalcularTotalConPromociones(ordenReimpresion.Detalles);
    
    string ticketTexto;
    
    if (metodoPago.ToUpper().Contains("TARJETA"))
    {
        // ✅ FIX: la comisión se calcula sobre lo pagado con TARJETA, no sobre el total
        decimal comision = montoTarjeta * 0.05m;
        ticketTexto = GenerarTextoTicketConComision(ordenReimpresion, resultado, comision,
                                                     metodoPago, montoRecibido, cambio,
                                                     montoEfectivo, montoTarjeta, montoTransferencia);
    }
    else
    {
        ticketTexto = GenerarTextoTicket(ordenReimpresion, resultado, false,
                                          metodoPago, montoRecibido, cambio,
                                          montoEfectivo, montoTarjeta, montoTransferencia);
    }
                    
                    string printerName = RawPrinterHelper.GetDefaultPrinter();
                    if (!string.IsNullOrEmpty(printerName))
                    {
                        if (RawPrinterHelper.PrintRaw(printerName, ticketTexto))
                        {
                            MessageBox.Show("Ticket reimpreso exitosamente.", "Éxito", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            
                            if (frmRealPreview != null && !frmRealPreview.IsDisposed)
                            {
                                frmRealPreview.Close();
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("No se encontró una impresora predeterminada.", "Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Error al reimprimir: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una orden de la lista.", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };

        if (dgvMaster.Rows.Count > 0)
        {
            dgvMaster.Rows[0].Selected = true;
            dgvMaster.CurrentCell = dgvMaster.Rows[0].Cells[0];
        }

        frmHistorial.ShowDialog();
    }
    catch (Exception ex)
    {
        MessageBox.Show($"❌ Error al abrir la bitácora: {ex.Message}\n\n{ex.StackTrace}",
            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}



private void ConfigurarControlesPlato()
{
    gbPlato = new GroupBox
    {
        Text = "🍽️ Asignar Plato",
        Font = new Font("Segoe UI", 8, FontStyle.Bold),
        BackColor = Color.FromArgb(255, 240, 220)
    };

    nudAsignarPlato = new NumericUpDown
    {
        Location = new Point(58, 20),
        Size = new Size(50, 22),
        Minimum = 1, Maximum = 99, Value = 1,
        Font = new Font("Segoe UI", 9)
    };

    var lblPlato = new Label
    {
        Text = "Plato #:",
        Location = new Point(4, 22),
        Size = new Size(52, 18),
        Font = new Font("Segoe UI", 8)
    };

    // Botones sin Location/Size — los asigna ConfigurarPosiciones()
    btnAsignarPlato = new Button
    {
        Text = "📦 Asignar",
        BackColor = Color.FromArgb(255, 150, 50), ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8, FontStyle.Bold),
        Cursor = Cursors.Hand
    };
    btnAsignarPlato.Click += BtnAsignarPlato_Click;

    btnQuitarPlato = new Button
    {
        Text = "❌ Quitar",
        BackColor = Color.FromArgb(200, 50, 50), ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8, FontStyle.Bold),
        Cursor = Cursors.Hand
    };
    btnQuitarPlato.Click += BtnQuitarPlato_Click;

    gbPlato.Controls.AddRange(new Control[] { lblPlato, nudAsignarPlato, btnAsignarPlato, btnQuitarPlato });
    _tlpCaptura!.Controls.Add(gbPlato);
    gbPlato.BringToFront();

    var tbl = _tlpCaptura!;
tbl.Controls.Add(gbPlato, 0, 3);
tbl.RowStyles[3] = new RowStyle(SizeType.Absolute, 90);
tbl.SetColumnSpan(gbPlato, 2); // ocupa las 2 columnas

}

private void BtnAsignarPlato_Click(object? sender, EventArgs e)
{
    if (_ordenActiva == null)
    {
        MessageBox.Show("⚠️ Primero selecciona una mesa o servicio.", "Aviso");
        return;
    }

    if (dgvTicket.SelectedRows.Count == 0)
    {
        MessageBox.Show("📌 Selecciona al menos un producto del ticket.", "Aviso");
        return;
    }

    int numeroPlato = (int)nudAsignarPlato.Value;

    foreach (DataGridViewRow row in dgvTicket.SelectedRows)
    {
        if (row.Cells["IdDetalle"]?.Value != null)
        {
            int idDetalle = Convert.ToInt32(row.Cells["IdDetalle"].Value);
            _db.ActualizarGrupoPlato(idDetalle, numeroPlato);
        }
    }

    _ordenActiva.Detalles = _db.ObtenerDetallesDeOrden(_ordenActiva.IdOrden);
    RefrescarTicket();

    MessageBox.Show($"✅ Productos asignados al Plato #{numeroPlato}.", 
        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
}

private void BtnQuitarPlato_Click(object? sender, EventArgs e)
{
    if (_ordenActiva == null)
    {
        MessageBox.Show("⚠️ Primero selecciona una mesa o servicio.", "Aviso");
        return;
    }

    if (dgvTicket.SelectedRows.Count == 0)
    {
        MessageBox.Show("📌 Selecciona al menos un producto del ticket.", "Aviso");
        return;
    }

    if (MessageBox.Show("¿Quitar los productos seleccionados de su grupo de plato?", 
        "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
    {
        return;
    }

    foreach (DataGridViewRow row in dgvTicket.SelectedRows)
    {
        if (row.Cells["IdDetalle"]?.Value != null)
        {
            int idDetalle = Convert.ToInt32(row.Cells["IdDetalle"].Value);
            _db.ActualizarGrupoPlato(idDetalle, null);
        }
    }

    _ordenActiva.Detalles = _db.ObtenerDetallesDeOrden(_ordenActiva.IdOrden);
    RefrescarTicket();

    MessageBox.Show($"✅ Productos desagrupados.", 
        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
        private void RefrescarEstadoMesas()
        {
            var ordenesAbiertas = _db.ObtenerOrdenesAbiertas();
            var mesasOcupadas = new HashSet<string>(ordenesAbiertas.Select(o => o.NumeroMesa), StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < btnMesas.Length; i++)
            {
                string nombreMesa = $"Mesa {i + 1}";
                bool ocupada = mesasOcupadas.Contains(nombreMesa);

                if (ocupada)
                {
                    btnMesas[i].BackColor = Color.FromArgb(200, 50, 50);
                    var orden = ordenesAbiertas.First(o => o.NumeroMesa.Equals(nombreMesa, StringComparison.OrdinalIgnoreCase));
                    btnMesas[i].Text = $"🔴 MESA {i + 1}\n${orden.Total:F2}";
                }
                else
                {
                    btnMesas[i].BackColor = Color.FromArgb(0, 150, 80);
                    btnMesas[i].Text      = $"🪑 MESA {i + 1}";
                }
            }
        }


private void CargarOrden(int idOrden)
{
    var ordenesAbiertas = _db.ObtenerOrdenesAbiertas();
    _ordenActiva = ordenesAbiertas.FirstOrDefault(o => o.IdOrden == idOrden);
    if (_ordenActiva == null) return;

    _ordenActiva.Detalles = _db.ObtenerDetallesDeOrden(idOrden);

    lblMesaActiva.Text = $"📋 {_ordenActiva.NumeroMesa}";
    lblMesaActiva.ForeColor = Color.FromArgb(180, 50, 0);

    RefrescarTicket();
}

        private void BtnMesa_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            string nombreMesa = btn.Tag?.ToString() ?? "";

            var ordenExisting = _db.ObtenerOrdenesAbiertas().FirstOrDefault(o => o.NumeroMesa.Equals(nombreMesa, StringComparison.OrdinalIgnoreCase));

            if (ordenExisting != null) CargarOrden(ordenExisting.IdOrden);
            else CargarOrden(_db.AbrirOrden(nombreMesa));
        }

        // ── [PUNTO 4 Y 5] INTERCEPCIÓN DE SERVICIOS ESPECIALES Y CONFIGURACIÓN DE ENVÍO ──
        private void BtnServicioEspecial_Click(object? sender, EventArgs e)
{
    if (sender is not Button btn) return;
    string tipo = btn.Tag?.ToString() ?? "Para Llevar";

    // ============================================================
    // 1. OBTENER TODAS LAS ÓRDENES ABIERTAS DEL TIPO SELECCIONADO
    // ============================================================
    var ordenesAbiertas = _db.ObtenerOrdenesAbiertas();
    
    var ordenesDelTipo = new List<Orden>();
    if (tipo.Equals("Para Llevar", StringComparison.OrdinalIgnoreCase))
    {
        ordenesDelTipo = ordenesAbiertas
            .Where(o => o.NumeroMesa.StartsWith("Llevar", StringComparison.OrdinalIgnoreCase) ||
                        o.NumeroMesa.Equals("Para Llevar", StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
    else if (tipo.Equals("A Domicilio", StringComparison.OrdinalIgnoreCase))
    {
        ordenesDelTipo = ordenesAbiertas
            .Where(o => o.NumeroMesa.StartsWith("Dom", StringComparison.OrdinalIgnoreCase) ||
                        o.NumeroMesa.Equals("A Domicilio", StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // ============================================================
    // 2. CREAR VENTANA DE SELECCIÓN (MÁS ALTA)
    // ============================================================
    using (Form frmSelector = new Form())
    {
        frmSelector.Text = $"📋 {tipo} - Órdenes Abiertas";
        frmSelector.Size = new Size(850, 650);  // ✅ ANTES: 520, AHORA: 560
        frmSelector.StartPosition = FormStartPosition.CenterParent;
        frmSelector.FormBorderStyle = FormBorderStyle.FixedDialog;
        frmSelector.MaximizeBox = false;
        frmSelector.MinimizeBox = false;
        frmSelector.BackColor = Color.FromArgb(240, 240, 240);

        // ── TableLayoutPanel para dividir la ventana ──
        TableLayoutPanel tlpPrincipal = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.White,
            Padding = new Padding(0)
        };

        // Filas: Título (auto), Estadísticas (auto), DataGridView (relleno)
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));  // ✅ ANTES: 50, AHORA: 55 (Título)
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));  // ✅ ANTES: 40, AHORA: 50 (Estadísticas)
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // DataGridView

        // ── Fila 1: Título ──
        Label lblTitulo = new Label
        {
            Text = $"📋 {tipo} - Selecciona una orden para continuar",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Color.FromArgb(50, 50, 50),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(20, 0, 0, 0),
            BackColor = Color.White
        };
        tlpPrincipal.Controls.Add(lblTitulo, 0, 0);

        // ── Fila 2: Estadísticas ──
        Panel pnlStats = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(245, 245, 245),
            Padding = new Padding(20, 8, 20, 8)  // ✅ MÁS PADDING
        };

        Label lblTotal = new Label
        {
            Text = $"Total: {ordenesDelTipo.Count} órdenes abiertas",
            Dock = DockStyle.Left,
            Width = 300,  // ✅ MÁS ANCHO
            Font = new Font("Segoe UI", 11, FontStyle.Bold),  // ✅ MÁS GRANDE
            ForeColor = Color.FromArgb(80, 80, 80),
            TextAlign = ContentAlignment.MiddleLeft
        };
        pnlStats.Controls.Add(lblTotal);

        decimal totalGeneral = ordenesDelTipo.Sum(o => o.Total);
        
        Label lblTotalVentas = new Label
        {
            Text = $"💰 Total: ${totalGeneral:F2}",
            Dock = DockStyle.Right,
            Width = 200,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),  // ✅ MÁS GRANDE
            ForeColor = Color.FromArgb(0, 150, 80),
            TextAlign = ContentAlignment.MiddleRight
        };
        pnlStats.Controls.Add(lblTotalVentas);

        // Línea divisoria debajo de estadísticas
        Panel pnlDivisor = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 2,
            BackColor = Color.FromArgb(220, 220, 220)
        };
        pnlStats.Controls.Add(pnlDivisor);

        tlpPrincipal.Controls.Add(pnlStats, 0, 1);

        // ── Fila 3: DataGridView ──
        Panel pnlContenedor = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(10, 8, 10, 8)
        };

        DataGridView dgvOrdenes = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            Font = new Font("Segoe UI", 10),
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
            RowTemplate = { Height = 32 },
            Margin = new Padding(0),
            GridColor = Color.FromArgb(230, 230, 230)
        };

        // Agregar columnas
        dgvOrdenes.Columns.Add("Id", "ID");
        dgvOrdenes.Columns.Add("Cliente", "Cliente");
        dgvOrdenes.Columns.Add("Total", "Total");
        dgvOrdenes.Columns.Add("Hora", "Hora");
        dgvOrdenes.Columns.Add("Nota", "Nota");

        // Estilo de columnas
        dgvOrdenes.Columns["Id"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgvOrdenes.Columns["Id"].Width = 50;
        dgvOrdenes.Columns["Cliente"].Width = 250;
        dgvOrdenes.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dgvOrdenes.Columns["Total"].DefaultCellStyle.Format = "C2";
        dgvOrdenes.Columns["Total"].Width = 120;
        dgvOrdenes.Columns["Hora"].Width = 80;
        dgvOrdenes.Columns["Nota"].Width = 50;
        dgvOrdenes.Columns["Nota"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

        pnlContenedor.Controls.Add(dgvOrdenes);
        tlpPrincipal.Controls.Add(pnlContenedor, 0, 2);

        frmSelector.Controls.Add(tlpPrincipal);

        // ============================================================
        // CARGAR ÓRDENES EN EL DATAGRIDVIEW
        // ============================================================
        void CargarOrdenes()
        {
            dgvOrdenes.Rows.Clear();

            var ordenesActuales = _db.ObtenerOrdenesAbiertas();
            
            var ordenesFiltradas = new List<Orden>();
            if (tipo.Equals("Para Llevar", StringComparison.OrdinalIgnoreCase))
            {
                ordenesFiltradas = ordenesActuales
                    .Where(o => o.NumeroMesa.StartsWith("Llevar", StringComparison.OrdinalIgnoreCase) ||
                                o.NumeroMesa.Equals("Para Llevar", StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            else if (tipo.Equals("A Domicilio", StringComparison.OrdinalIgnoreCase))
            {
                ordenesFiltradas = ordenesActuales
                    .Where(o => o.NumeroMesa.StartsWith("Dom", StringComparison.OrdinalIgnoreCase) ||
                                o.NumeroMesa.Equals("A Domicilio", StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            lblTotal.Text = $"Total: {ordenesFiltradas.Count} órdenes abiertas";
            decimal totalGeneral2 = ordenesFiltradas.Sum(o => o.Total);
            lblTotalVentas.Text = $"💰 Total: ${totalGeneral2:F2}";

            if (ordenesFiltradas.Count == 0)
            {
                dgvOrdenes.Rows.Add("📭", "No hay órdenes abiertas", "", "", "");
                return;
            }

            foreach (var orden in ordenesFiltradas)
            {
                string cliente = orden.NumeroMesa;
                if (tipo.Equals("Para Llevar", StringComparison.OrdinalIgnoreCase))
                    cliente = cliente.Replace("Llevar - ", "").Replace("Para Llevar", "Sin nombre").Trim();
                else if (tipo.Equals("A Domicilio", StringComparison.OrdinalIgnoreCase))
                    cliente = cliente.Replace("Dom - ", "").Replace("A Domicilio", "Sin dirección").Trim();
                
                if (string.IsNullOrEmpty(cliente) || cliente == tipo)
                    cliente = tipo == "Para Llevar" ? "Sin nombre" : "Sin dirección";

                string nota = _db.ObtenerNotaGlobal(orden.IdOrden);
                string notaIcono = string.IsNullOrEmpty(nota) ? "" : "📝";

                int rowIndex = dgvOrdenes.Rows.Add(
                    orden.IdOrden.ToString(),
                    cliente,
                    orden.Total,
                    orden.HoraApertura.ToString("HH:mm"),
                    notaIcono
                );

                dgvOrdenes.Rows[rowIndex].Tag = orden.IdOrden;
            }

            dgvOrdenes.AutoResizeColumns();
            dgvOrdenes.AutoResizeRows();
        }

        // Cargar órdenes iniciales
        CargarOrdenes();

        // ── Panel de botones ──
        Panel pnlBotones = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 60,
            BackColor = Color.White,
            Padding = new Padding(10, 6, 10, 6)
        };

        // Botón "Nueva Orden"
        Button btnNueva = new Button
        {
            Text = "🆕 Nueva Orden",
            Dock = DockStyle.Left,
            Width = 130,
            Height = 40,
            BackColor = Color.FromArgb(52, 152, 219),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 8, 0)
        };
        btnNueva.FlatAppearance.BorderSize = 0;
        btnNueva.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
        btnNueva.Click += (s, ev) => {
            string datosEnvioAdicionales = "";
            decimal costoEnvio = 0m;

            if (tipo.Equals("A Domicilio", StringComparison.OrdinalIgnoreCase))
            {
                using (Form frmEnvio = new Form())
                {
                    frmEnvio.Text = "Configuración de Reparto / Envío";
                    frmEnvio.Size = new Size(400, 250);
                    frmEnvio.StartPosition = FormStartPosition.CenterParent;
                    frmEnvio.FormBorderStyle = FormBorderStyle.FixedDialog;
                    frmEnvio.MaximizeBox = false;

                    Label lblDir = new Label { Text = "Dirección de Entrega:", Left = 20, Top = 20, Width = 150 };
                    TextBox txtDir = new TextBox { Left = 20, Top = 45, Width = 340 };
                    Label lblCosto = new Label { Text = "Costo de Envío ($):", Left = 20, Top = 85, Width = 150 };
                    NumericUpDown numCosto = new NumericUpDown { Left = 20, Top = 110, Width = 120, Minimum = 0, Maximum = 500, Value = 30 };

                    Button btnAceptar = new Button { Text = "Confirmar", Left = 260, Top = 150, Width = 100, DialogResult = DialogResult.OK };

                    frmEnvio.Controls.AddRange(new Control[] { lblDir, txtDir, lblCosto, numCosto, btnAceptar });
                    frmEnvio.AcceptButton = btnAceptar;

                    if (frmEnvio.ShowDialog() == DialogResult.OK)
                    {
                        if (string.IsNullOrWhiteSpace(txtDir.Text))
                        {
                            MessageBox.Show("Dirección inválida. Se registrará sin dirección específica.", "Aviso");
                        }
                        
                        datosEnvioAdicionales = txtDir.Text;
                        costoEnvio = numCosto.Value;
                        _direccionEnvioActual = datosEnvioAdicionales;
                        _costoEnvioActual = costoEnvio;
                    }
                    else return;
                }
            }
            else if (tipo.Equals("Para Llevar", StringComparison.OrdinalIgnoreCase))
            {
                using (var frmNombre = new FormNuevaOrden())
                {
                    if (frmNombre.ShowDialog() == DialogResult.OK)
                    {
                        _nombreClienteActual = frmNombre.NombreCliente;
                    }
                    else return;
                }
            }

            string identificadorFinal = tipo;
            if (tipo.Equals("A Domicilio", StringComparison.OrdinalIgnoreCase))
            {
                identificadorFinal = $"Dom - {datosEnvioAdicionales}".Trim();
                if (identificadorFinal == "Dom -") identificadorFinal = "A Domicilio";
            }
            else if (tipo.Equals("Para Llevar", StringComparison.OrdinalIgnoreCase))
            {
                identificadorFinal = $"Llevar - {_nombreClienteActual}";
                if (identificadorFinal == "Llevar -") identificadorFinal = "Para Llevar";
            }

            int nuevaOrdenId = _db.AbrirOrden(identificadorFinal);

            if (costoEnvio > 0)
            {
                _db.AgregarDetalle(new DetalleOrden
                {
                    IdOrden = nuevaOrdenId,
                    ProductoNombre = "Cargo por Envío",
                    Cantidad = 1,
                    PrecioUnitario = costoEnvio,
                    Subtotal = costoEnvio
                });
            }

            CargarOrden(nuevaOrdenId);
            RefrescarEstadoMesas();
            frmSelector.DialogResult = DialogResult.Cancel;
            frmSelector.Close();
        };
        pnlBotones.Controls.Add(btnNueva);

        // Botón "Abrir / Continuar"
        Button btnAbrir = new Button
        {
            Text = "📂 Abrir Orden",
            Dock = DockStyle.Left,
            Width = 130,
            Height = 40,
            BackColor = Color.FromArgb(46, 204, 113),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 8, 0)
        };
        btnAbrir.FlatAppearance.BorderSize = 0;
        btnAbrir.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 174, 96);
        btnAbrir.Click += (s, ev) => {
            if (dgvOrdenes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una orden de la lista.", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            object? tag = dgvOrdenes.SelectedRows[0].Tag;
            if (tag is int idOrden)
            {
                CargarOrden(idOrden);
                RefrescarEstadoMesas();
                frmSelector.DialogResult = DialogResult.Cancel;
                frmSelector.Close();
            }
        };
        pnlBotones.Controls.Add(btnAbrir);

        // Botón "Cobrar y Cerrar"
        Button btnCobrar = new Button
        {
            Text = "💰 Cobrar y Cerrar",
            Dock = DockStyle.Left,
            Width = 150,
            Height = 40,
            BackColor = Color.FromArgb(230, 126, 34),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 8, 0)
        };
        btnCobrar.FlatAppearance.BorderSize = 0;
        btnCobrar.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 84, 0);
        btnCobrar.Click += (s, ev) => {
            if (dgvOrdenes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una orden de la lista.", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            object? tag = dgvOrdenes.SelectedRows[0].Tag;
            if (tag is int idOrden)
            {
                CargarOrden(idOrden);
                frmSelector.DialogResult = DialogResult.Cancel;
                frmSelector.Close();
                BtnCobrar_Click(sender, e);
            }
        };
        pnlBotones.Controls.Add(btnCobrar);

// ✅ NUEVO: Botón para editar nombre/dirección
Button btnEditarDatos = new Button
{
    Text = "✏️ Editar Datos",
    Dock = DockStyle.Left,
    Width = 130,
    Height = 40,
    BackColor = Color.FromArgb(100, 150, 255),
    ForeColor = Color.White,
    FlatStyle = FlatStyle.Flat,
    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
    Cursor = Cursors.Hand,
    Margin = new Padding(0, 0, 8, 0)
};
btnEditarDatos.FlatAppearance.BorderSize = 0;
btnEditarDatos.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 120, 200);
btnEditarDatos.Click += (s, ev) => {
    if (dgvOrdenes.SelectedRows.Count == 0)
    {
        MessageBox.Show("Selecciona una orden de la lista.", "Aviso",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    object? tag = dgvOrdenes.SelectedRows[0].Tag;
    if (tag is int idOrdenSeleccionada)
    {
        EditarDatosOrden(idOrdenSeleccionada, tipo);
    }
};
pnlBotones.Controls.Add(btnEditarDatos);

        // Botón "Cancelar"
        Button btnCancelar = new Button
        {
            Text = "❌ Cancelar",
            Dock = DockStyle.Right,
            Width = 90,
            Height = 40,
            BackColor = Color.FromArgb(200, 200, 200),
            ForeColor = Color.FromArgb(80, 80, 80),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnCancelar.FlatAppearance.BorderSize = 0;
        btnCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 180, 180);
        btnCancelar.Click += (s, ev) => {
            frmSelector.DialogResult = DialogResult.Cancel;
            frmSelector.Close();
        };
        pnlBotones.Controls.Add(btnCancelar);

        frmSelector.Controls.Add(pnlBotones);

        // ── Doble click para abrir orden ──
        dgvOrdenes.CellDoubleClick += (s, ev) => {
            if (ev.RowIndex >= 0 && dgvOrdenes.Rows[ev.RowIndex].Tag is int idOrden)
            {
                CargarOrden(idOrden);
                RefrescarEstadoMesas();
                frmSelector.DialogResult = DialogResult.Cancel;
                frmSelector.Close();
            }
        };

        // ── Mostrar la ventana ──
        frmSelector.ShowDialog();
    }
}

// ── Clase auxiliar para los items del ListBox ──
private class OrdenItem
{
    public int IdOrden { get; set; }
    public string Cliente { get; set; } = "";
    public string Hora { get; set; } = "";
    public decimal Total { get; set; }
    public decimal CostoEnvio { get; set; }
    public string Nota { get; set; } = "";
}

        private void CboProducto_CambioSeleccion(object? sender, EventArgs e)
{
    string producto = cboProducto.SelectedItem?.ToString() ?? "";
    cboMasa.Items.Clear();
    cboOpcionMaiz.Items.Clear();

    if (MASAS_PERMITIDAS.TryGetValue(producto, out var masas))
    {
        foreach (var m in masas) cboMasa.Items.Add(m);
        cboMasa.Enabled = masas.Length > 1;
        if (masas.Length == 1) cboMasa.SelectedIndex = 0;
    }
    else cboMasa.Enabled = false;

    cboGuiso.Enabled = REQUIEREN_GUISO.Contains(producto);
    
    // ✅ Ocultar opción Maíz inicialmente (se mostrará en CboMasa_CambioSeleccion)
    lblOpcionMaiz.Visible = false;
    cboOpcionMaiz.Visible = false;

    ActualizarPrecioPreview();
}
 



 private void CboMasa_CambioSeleccion(object? sender, EventArgs e)
{
    string producto = cboProducto.SelectedItem?.ToString() ?? "";
    string masa     = cboMasa.SelectedItem?.ToString()    ?? "";

    // ✅ Verificar si el producto es Gorditas con masa Maíz
    bool esGorditaMaiz = producto.Contains("Gorditas", StringComparison.OrdinalIgnoreCase) && masa == "Maíz";
    bool esGorditaIndividual = producto.Contains("Gordita Individual", StringComparison.OrdinalIgnoreCase) && masa == "Maíz";
    
    // También mantener la lógica para Gordita Individual (si aún existe)
    if (producto.Contains("Gordita", StringComparison.OrdinalIgnoreCase) && masa == "Maíz")
    {
        cboOpcionMaiz.Items.Clear();
        cboOpcionMaiz.Items.AddRange(new[] { "Natural", "Dorada" });
        lblOpcionMaiz.Visible = true;
        cboOpcionMaiz.Visible = true;
    }
    else
    {
        lblOpcionMaiz.Visible = false;
        cboOpcionMaiz.Visible = false;
    }
    ActualizarPrecioPreview();
}

        private void ActualizarPrecioPreview()
        {
            string producto = cboProducto.SelectedItem?.ToString() ?? "";
            if (MENU.TryGetValue(producto, out decimal precio))
                lblPrecioPreview.Text = $"${precio * (int)nudCantidad.Value:F2}";
            else
                lblPrecioPreview.Text = "$0.00";
        }

        // Control de habilitación del combo de guisos según la selección de captura rápida
private void CboProductoRapido_CambioSeleccion(object? sender, EventArgs e)
{
    if (cboProductoRapido.SelectedItem == null) return;
    string seleccionado = cboProductoRapido.SelectedItem.ToString() ?? "";

    if (seleccionado.Contains("Coca Cola") || seleccionado.Contains("Bebida") || 
        seleccionado.Contains("Frutsi") || seleccionado.Contains("Café"))
    {
        cboGuiso.Enabled = false;
    }
    else
    {
        cboGuiso.Enabled = true;
    }
}

// ── FLUJO AUTOMATIZADO DESDE EL PANEL IZQUIERDO DE CAPTURA RÁPIDA ──
private void BtnAgregarProducto_Click(object? sender, EventArgs e)
{
    if (_ordenActiva == null)
    {
        MessageBox.Show("Primero selecciona una mesa o servicio.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    string producto = cboProducto.SelectedItem?.ToString() ?? "";
    if (string.IsNullOrEmpty(producto)) return;

    decimal precioBase = MENU[producto];
    int cantidadMultiplicador = (int)nudCantidad.Value;

    // ============================================================
    // FLUJO PARA TACOS, GORDITAS Y EMPALMES
    // ============================================================
    if (producto == "Tacos" || producto == "Gorditas" || producto == "Empalmes")
    {
        // 1. Obtener masa y opciones con PopupSelector
        string? masaSeleccionada = null;
        string? opcionMaizSeleccionada = null;

        if (producto == "Tacos")
        {
            string[] masas = { "Vapor", "Maíz", "Harina" };
            masaSeleccionada = PopupSelector.Mostrar("Seleccionar Tipo de Masa para Tacos", masas);
            if (string.IsNullOrEmpty(masaSeleccionada)) return;
        }
        else if (producto == "Gorditas")
        {
            string[] masas = { "Harina", "Maíz" };
            masaSeleccionada = PopupSelector.Mostrar("Seleccionar Tipo de Masa para Gorditas", masas);
            if (string.IsNullOrEmpty(masaSeleccionada)) return;
            
            if (masaSeleccionada == "Maíz")
            {
                string[] opciones = { "Natural", "Dorada" };
                opcionMaizSeleccionada = PopupSelector.Mostrar("Seleccionar Opción para Maíz", opciones);
                if (string.IsNullOrEmpty(opcionMaizSeleccionada)) return;
            }
        }
        else if (producto == "Empalmes")
        {
            masaSeleccionada = "Maíz";
        }

        // 2. Obtener el precio por pieza
        decimal precioPorPieza;
        if (producto == "Tacos")
        {
            precioPorPieza = masaSeleccionada == "Vapor" ? 10m : 16m;
        }
        
        else if (producto == "Gorditas")
        {
            precioPorPieza = masaSeleccionada == "Harina" ? 24m : 22m;
        }
        else // Empalmes
        {
            precioPorPieza = 40m;
        }

        // 3. Mostrar diálogo para asignar guisos
        using (Form frmGuisos = new Form())
        {
            frmGuisos.Text = $"Distribuir {producto} por guiso";
            frmGuisos.Size = new Size(700, 850);      // ✅ Más grande
            frmGuisos.StartPosition = FormStartPosition.CenterParent;
            frmGuisos.FormBorderStyle = FormBorderStyle.Sizable;  // ✅ Ahora se puede redimensionar
            frmGuisos.MaximizeBox = true;
            frmGuisos.AutoScroll = true;               // ✅ Scroll de respaldo si no cabe

            // Mostrar información
            string tituloInfo = producto == "Tacos" 
                ? $"Tipo: {masaSeleccionada} | Precio: ${precioPorPieza} c/u"
                : producto == "Gorditas" && !string.IsNullOrEmpty(opcionMaizSeleccionada)
                    ? $"Tipo: {masaSeleccionada} {opcionMaizSeleccionada} | Precio: ${precioPorPieza} c/u"
                    : $"Precio: ${precioPorPieza} c/u";
            
            Label lblInfo = new Label 
            { 
                Text = tituloInfo,
                Top = 15, Left = 20, Width = 500, 
                Font = new Font("Segoe UI", 12f, FontStyle.Bold) 
            };
            frmGuisos.Controls.Add(lblInfo);

            int topOffset = 65;
            Dictionary<string, NumericUpDown> controlesNumericos = new();

            foreach (var guiso in GUISOS)
            {
                Label lblG = new Label 
                { 
                    Text = guiso, 
                    Top = topOffset, 
                    Left = 25, 
                    Width = 230,               // ✅ antes 175, ya no se corta el texto
                    Height = 48,
                    Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft 
                };

                NumericUpDown nudG = new NumericUpDown 
                { 
                    Top = topOffset, 
                    Left = 260,                // ✅ ajustado
                    Width = 70, 
                    Height = 48,
                    Minimum = 0, 
                    Maximum = 99, 
                    Value = 0,
                    Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                    TextAlign = HorizontalAlignment.Center,
                    BackColor = Color.White,
                    ForeColor = Color.Black,
                    BorderStyle = BorderStyle.FixedSingle
                };

                if (nudG.Controls.Count > 1)
                {
                    nudG.Controls[0].Visible = false;
                }

                Button btnMas = new Button
                {
                    Text = "➕",
                    Top = topOffset,
                    Left = 335,                // ✅ ajustado
                    Width = 60,
                    Height = 48,
                    Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                    BackColor = Color.FromArgb(46, 125, 50),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnMas.FlatAppearance.BorderSize = 0;
                btnMas.Click += (s, ev) => {
                    if (nudG.Value < nudG.Maximum) nudG.Value += 1;
                };

                Button btnMenos = new Button
                {
                    Text = "➖",
                    Top = topOffset,
                    Left = 400,                // ✅ ajustado
                    Width = 60,
                    Height = 48,
                    Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                    BackColor = Color.FromArgb(198, 40, 40),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnMenos.FlatAppearance.BorderSize = 0;
                btnMenos.Click += (s, ev) => {
                    if (nudG.Value > nudG.Minimum) nudG.Value -= 1;
                };

                frmGuisos.Controls.Add(lblG);
                frmGuisos.Controls.Add(nudG);
                frmGuisos.Controls.Add(btnMas);
                frmGuisos.Controls.Add(btnMenos);
                controlesNumericos[guiso] = nudG;

                topOffset += 60;

                }

            

           

            // Label de total
            Label lblTotalPiezas = new Label 
            { 
                Text = "Total piezas: 0", 
                Top = topOffset, 
                Left = 25, 
                Width = 250, 
                Height = 35,
                ForeColor = Color.Blue, 
                Font = new Font("Segoe UI", 14f, FontStyle.Bold) 
            };
            frmGuisos.Controls.Add(lblTotalPiezas);

            

            // Label de descuento (solo para Tacos)
            if (producto == "Tacos")
            {
                Label lblDescuento = new Label 
                { 
                    Text = "Promoción: 5+ piezas + Coca 355ml = descuento",
                    Top = topOffset, 
                    Left = 25, 
                    Width = 400, 
                    Height = 30,
                    ForeColor = Color.Green, 
                    Font = new Font("Segoe UI", 11f, FontStyle.Italic) 
                };
                frmGuisos.Controls.Add(lblDescuento);
                topOffset += 35;
            }

            topOffset += 20;

            // Actualizar total en tiempo real (al mover +/- de cada guiso)
            foreach (var kvp in controlesNumericos)
            {
                kvp.Value.ValueChanged += (s, ev) => {
                    int suma = controlesNumericos.Values.Sum(n => (int)n.Value);
                    lblTotalPiezas.Text = $"Total piezas: {suma}";
                };
            }

            // Botón Aceptar
            Button btnOk = new Button 
            { 
                Text = "✅ AGREGAR", 
                Top = topOffset, 
                Left = 270, 
                Width = 200, 
                Height = 60,
                BackColor = Color.Orange, 
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 130, 50);
            btnOk.Click += (s, ev) => {
                int sumaTotal = controlesNumericos.Values.Sum(n => (int)n.Value);
                if (sumaTotal == 0)
                {
                    MessageBox.Show("Debes seleccionar al menos una pieza.", "Aviso", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                frmGuisos.DialogResult = DialogResult.OK;
            };

            frmGuisos.Controls.Add(btnOk);
            frmGuisos.AcceptButton = btnOk;

            // Botón Cancelar
            Button btnCancelar = new Button
            {
                Text = "❌ CANCELAR",
                Top = topOffset + 80,
                Left = 140,
                Width = 120,
                Height = 60,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 200, 200);
            btnCancelar.Click += (s, ev) => {
                frmGuisos.DialogResult = DialogResult.Cancel;
            };
            frmGuisos.Controls.Add(btnCancelar);

            if (frmGuisos.ShowDialog() != DialogResult.OK)
                return;

            // Obtener los guisos seleccionados
            var guisosSeleccionados = controlesNumericos
                .Where(x => x.Value.Value > 0)
                .ToDictionary(x => x.Key, x => (int)x.Value.Value);

            if (guisosSeleccionados.Count == 0)
                return;

            // Calcular el total de piezas
            int totalPiezas = guisosSeleccionados.Values.Sum();

            // Construir el nombre del producto
            string nombreBase = producto;
            string detalles = "";

            if (producto == "Tacos" && !string.IsNullOrEmpty(masaSeleccionada))
            {
                detalles = $"({masaSeleccionada})";
            }
            else if (producto == "Gorditas" && !string.IsNullOrEmpty(masaSeleccionada))
            {
                if (!string.IsNullOrEmpty(opcionMaizSeleccionada))
                {
                    detalles = $"({masaSeleccionada} {opcionMaizSeleccionada})";
                }
                else
                {
                    detalles = $"({masaSeleccionada})";
                }
            }
            else if (producto == "Empalmes" && !string.IsNullOrEmpty(masaSeleccionada))
            {
                detalles = $"({masaSeleccionada})";
            }

            string nombreCompleto = nombreBase;
            if (!string.IsNullOrEmpty(detalles))
                nombreCompleto += $"\n{detalles}";

            foreach (var guiso in guisosSeleccionados)
            {
                nombreCompleto += $"\n{guiso.Key} ({guiso.Value} pzas)";
            }

            decimal subtotal = precioPorPieza * totalPiezas;

            var detalle = new DetalleOrden
            {
                IdOrden = _ordenActiva.IdOrden,
                ProductoNombre = nombreCompleto,
                TipoMasa = masaSeleccionada,
                OpcionMaiz = opcionMaizSeleccionada,
                Guiso = null,
                Cantidad = totalPiezas,
                PrecioUnitario = precioPorPieza,
                Subtotal = subtotal,
                Observacion = null,
                GrupoPlato = null,
                ProductoPadreId = null,
                ObservacionGuiso = null
            };
            _db.AgregarDetalle(detalle);
        }
    }


    
    // ============================================================
    // FLUJO PARA QUESADILLAS (Múltiples guisos - Mitad y Mitad)
    // ============================================================
    else if (PRODUCTOS_MULTI_GUISO.Contains(producto))
    {
        // 1. Seleccionar masa con PopupSelector
        string[] masas = { "Harina", "Maíz" };
        string? masaSeleccionada = PopupSelector.Mostrar("Seleccionar Tipo de Masa para Quesadilla", masas);
        if (string.IsNullOrEmpty(masaSeleccionada)) return;

        // 2. Mostrar diálogo de quesadillas
        using (Form frmGuisosQuesadilla = new Form())
        {
            frmGuisosQuesadilla.Text = "Seleccionar Guisos para Quesadilla";
            frmGuisosQuesadilla.Size = new Size(500, 480);
            frmGuisosQuesadilla.StartPosition = FormStartPosition.CenterParent;
            frmGuisosQuesadilla.FormBorderStyle = FormBorderStyle.FixedDialog;
            frmGuisosQuesadilla.MaximizeBox = false;

            // Mostrar información
            Label lblInfo = new Label 
            { 
                Text = $"Tipo de masa: {masaSeleccionada}\nSelecciona 1 o 2 guisos para tu quesadilla:", 
                Top = 15, 
                Left = 20, 
                Width = 450, 
                Height = 50,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold) 
            };
            frmGuisosQuesadilla.Controls.Add(lblInfo);

            // CheckBox para "Mitad y Mitad"
            CheckBox chkMitadMitad = new CheckBox
            {
                Text = "Mitad y Mitad (2 guisos)",
                Top = 70,
                Left = 20,
                Width = 200,
                Height = 30,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 240, 220)
            };
            frmGuisosQuesadilla.Controls.Add(chkMitadMitad);

            // Separador visual
            Panel pnlSeparador = new Panel
            {
                Top = 105,
                Left = 20,
                Width = 450,
                Height = 2,
                BackColor = Color.LightGray
            };
            frmGuisosQuesadilla.Controls.Add(pnlSeparador);

            // ComboBox para guiso 1
            Label lblGuiso1 = new Label
            {
                Text = "Guiso 1:",
                Top = 125,
                Left = 20,
                Width = 80,
                Height = 35,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold)
            };
            frmGuisosQuesadilla.Controls.Add(lblGuiso1);

            ComboBox cboGuiso1 = new ComboBox
            {
                Top = 122,
                Left = 110,
                Width = 350,
                Height = 38,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 12f)
            };
            foreach (var g in GUISOS)
                cboGuiso1.Items.Add(g);
            if (cboGuiso1.Items.Count > 0)
                cboGuiso1.SelectedIndex = 0;
            frmGuisosQuesadilla.Controls.Add(cboGuiso1);

            // ComboBox para guiso 2 (inicialmente deshabilitado)
            Label lblGuiso2 = new Label
            {
                Text = "Guiso 2:",
                Top = 175,
                Left = 20,
                Width = 80,
                Height = 35,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Enabled = false
            };
            frmGuisosQuesadilla.Controls.Add(lblGuiso2);

            ComboBox cboGuiso2 = new ComboBox
            {
                Top = 172,
                Left = 110,
                Width = 350,
                Height = 38,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 12f),
                Enabled = false
            };
            foreach (var g in GUISOS)
                cboGuiso2.Items.Add(g);
            if (cboGuiso2.Items.Count > 0)
                cboGuiso2.SelectedIndex = 0;
            frmGuisosQuesadilla.Controls.Add(cboGuiso2);

            // Label informativo de cantidad
            Label lblCantidadInfo = new Label
            {
                Text = $"Cantidad de quesadillas: {cantidadMultiplicador}",
                Top = 225,
                Left = 20,
                Width = 450,
                Height = 30,
                Font = new Font("Segoe UI", 11f, FontStyle.Italic),
                ForeColor = Color.Gray
            };
            frmGuisosQuesadilla.Controls.Add(lblCantidadInfo);

            // Botón Aceptar
            Button btnOk = new Button
            {
                Text = "✅ AGREGAR QUESADILLA",
                Top = 280,
                Left = 280,
                Width = 180,
                Height = 50,
                BackColor = Color.Orange,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 130, 50);

            // Evento para habilitar/deshabilitar el segundo guiso
            chkMitadMitad.CheckedChanged += (s, ev) => {
                bool habilitar = chkMitadMitad.Checked;
                cboGuiso2.Enabled = habilitar;
                lblGuiso2.Enabled = habilitar;
                
                if (!habilitar)
                {
                    cboGuiso2.SelectedIndex = 0;
                }
                
                btnOk.Text = habilitar ? "✅ AGREGAR (Mitad y Mitad)" : "✅ AGREGAR QUESADILLA";
                pnlSeparador.BackColor = habilitar ? Color.Orange : Color.LightGray;
            };

            btnOk.Click += (s, ev) => {
                if (cboGuiso1.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona al menos un guiso.", "Aviso", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<string> guisosSeleccionados = new List<string>();
                
                string? guiso1 = cboGuiso1.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(guiso1))
                {
                    guisosSeleccionados.Add(guiso1);
                }

                if (chkMitadMitad.Checked && cboGuiso2.SelectedItem != null)
                {
                    string? guiso2 = cboGuiso2.SelectedItem?.ToString();
                    if (!string.IsNullOrEmpty(guiso2))
                    {
                        if (!guisosSeleccionados.Contains(guiso2))
                        {
                            guisosSeleccionados.Add(guiso2);
                        }
                        else
                        {
                            MessageBox.Show("Los guisos no pueden ser iguales. Selecciona dos diferentes.", 
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                if (guisosSeleccionados.Count == 0)
                {
                    MessageBox.Show("Selecciona al menos un guiso válido.", "Aviso", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                frmGuisosQuesadilla.Tag = guisosSeleccionados;
                frmGuisosQuesadilla.DialogResult = DialogResult.OK;
            };
            frmGuisosQuesadilla.Controls.Add(btnOk);
            frmGuisosQuesadilla.AcceptButton = btnOk;

            // Botón Cancelar
            Button btnCancelar = new Button
            {
                Text = "❌ CANCELAR",
                Top = 280,
                Left = 160,
                Width = 110,
                Height = 50,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 200, 200);
            btnCancelar.Click += (s, ev) => {
                frmGuisosQuesadilla.DialogResult = DialogResult.Cancel;
            };
            frmGuisosQuesadilla.Controls.Add(btnCancelar);

            if (frmGuisosQuesadilla.ShowDialog() == DialogResult.OK)
            {
                object? tagValue = frmGuisosQuesadilla.Tag;
                if (tagValue is List<string> guisosSeleccionados && guisosSeleccionados.Count > 0)
                {
                    _db.AgregarDetalleConMultiplesGuisos(
                        _ordenActiva.IdOrden,
                        producto,
                        masaSeleccionada,
                        null,
                        guisosSeleccionados,
                        cantidadMultiplicador,
                        precioBase,
                        null
                    );
                }
                else
                {
                    return;
                }
            }
            else
            {
                return;
            }
        }
    }

// ============================================================
// FLUJO PARA "OTROS" (Producto personalizable)
// ============================================================
else if (producto == "Otros")
{
    using (Form frmOtros = new Form())
    {
        frmOtros.Text = "Producto Personalizado";
        frmOtros.Size = new Size(450, 480);
        frmOtros.StartPosition = FormStartPosition.CenterParent;
        frmOtros.FormBorderStyle = FormBorderStyle.FixedDialog;
        frmOtros.MaximizeBox = false;
        frmOtros.MinimizeBox = false;
        frmOtros.BackColor = Color.White;

        // Título
        Label lblTitulo = new Label
        {
            Text = "🧾 AGREGAR PRODUCTO PERSONALIZADO",
            Dock = DockStyle.Top,
            Height = 50,
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(52, 73, 94),
            TextAlign = ContentAlignment.MiddleCenter
        };
       

        // Panel central
        Panel pnlCentral = new Panel
{
    Dock = DockStyle.Fill,
    BackColor = Color.White,
    Padding = new Padding(20, 10, 20, 10)
};

Label lblDescripcion = new Label
{
    Text = "Descripción:",
    Top = 5,
    Left = 0,
    Width = 200,
    Height = 28,
    Font = new Font("Segoe UI", 11f, FontStyle.Bold),
    TextAlign = ContentAlignment.MiddleLeft
};
pnlCentral.Controls.Add(lblDescripcion);

TextBox txtDescripcion = new TextBox
{
    Top = 35,
    Left = 0,
    Width = 370,
    Height = 40,
    Font = new Font("Segoe UI", 13f),
    PlaceholderText = "Ej: Propina extra, Cargo adicional, etc.",
    BackColor = Color.White,
    BorderStyle = BorderStyle.FixedSingle
};
pnlCentral.Controls.Add(txtDescripcion);
       

        // Precio
        Label lblPrecio = new Label
        {
            Text = "Precio ($):",
            Top = 90,
            Left = 0,
            Width = 100,
            Height = 30,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        pnlCentral.Controls.Add(lblPrecio);

        NumericUpDown nudPrecio = new NumericUpDown
        {
            Top = 120,
            Left = 0,
            Width = 150,
            Height = 40,
            Minimum = 0,
            Maximum = 9999,
            Value = 0,
            DecimalPlaces = 2,
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            TextAlign = HorizontalAlignment.Center
        };
        pnlCentral.Controls.Add(nudPrecio);

        // Cantidad
        Label lblCantidad = new Label
        {
            Text = "Cantidad:",
            Top = 180,
            Left = 0,
            Width = 100,
            Height = 30,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        pnlCentral.Controls.Add(lblCantidad);

        NumericUpDown nudCantidadOtros = new NumericUpDown
        {
            Top = 235,
            Left = 0,
            Width = 100,
            Height = 40,
            Minimum = 1,
            Maximum = 999,
            Value = 1,
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            TextAlign = HorizontalAlignment.Center
        };
        pnlCentral.Controls.Add(nudCantidadOtros);

        // Total preview
        Label lblTotalPreview = new Label
        {
            Text = "Total: $0.00",
            Top = 290,
            Left = 0,
            Width = 370,
            Height = 35,
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            ForeColor = Color.FromArgb(46, 125, 50),
            TextAlign = ContentAlignment.MiddleRight,
            BackColor = Color.White
        };
        pnlCentral.Controls.Add(lblTotalPreview);

        // Actualizar preview en tiempo real
        nudPrecio.ValueChanged += (s, ev) => {
            decimal total = nudPrecio.Value * nudCantidadOtros.Value;
            lblTotalPreview.Text = $"Total: ${total:F2}";
        };
        nudCantidadOtros.ValueChanged += (s, ev) => {
            decimal total = nudPrecio.Value * nudCantidadOtros.Value;
            lblTotalPreview.Text = $"Total: ${total:F2}";
        };

        frmOtros.Controls.Add(pnlCentral);

        // Panel de botones
        Panel pnlBotones = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 70,
            BackColor = Color.White,
            Padding = new Padding(10, 10, 10, 10)
        };

        Button btnAceptar = new Button
        {
            Text = "✅ AGREGAR",
            Dock = DockStyle.Right,
            Width = 150,
            Height = 48,
            BackColor = Color.FromArgb(46, 125, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0)
        };
        btnAceptar.FlatAppearance.BorderSize = 0;
        btnAceptar.FlatAppearance.MouseOverBackColor = Color.FromArgb(56, 142, 60);
        btnAceptar.Click += (s, ev) => {
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Escribe una descripción para el producto.", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (nudPrecio.Value <= 0)
            {
                MessageBox.Show("El precio debe ser mayor a $0.", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmOtros.DialogResult = DialogResult.OK;
        };

        Button btnCancelar = new Button
        {
            Text = "❌ CANCELAR",
            Dock = DockStyle.Right,
            Width = 120,
            Height = 48,
            BackColor = Color.FromArgb(180, 180, 180),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0)
        };
        btnCancelar.FlatAppearance.BorderSize = 0;
        btnCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 200, 200);
        btnCancelar.Click += (s, ev) => { frmOtros.DialogResult = DialogResult.Cancel; };

        pnlBotones.Controls.Add(btnAceptar);
        pnlBotones.Controls.Add(btnCancelar);
        frmOtros.Controls.Add(pnlBotones);
frmOtros.Controls.Add(lblTitulo); 
        frmOtros.AcceptButton = btnAceptar;

        if (frmOtros.ShowDialog() == DialogResult.OK)
        {
            string descripcion = txtDescripcion.Text.Trim();
            decimal precio = nudPrecio.Value;
            int cantidad = (int)nudCantidadOtros.Value;
            decimal subtotal = precio * cantidad;

            // Construir nombre
            string nombreCompleto = $"Otros: {descripcion}";

            _db.AgregarDetalle(new DetalleOrden
            {
                IdOrden = _ordenActiva.IdOrden,
                ProductoNombre = nombreCompleto,
                TipoMasa = null,
                OpcionMaiz = null,
                Guiso = null,
                Cantidad = cantidad,
                PrecioUnitario = precio,
                Subtotal = subtotal,
                Observacion = null,
                GrupoPlato = null,
                ProductoPadreId = null,
                ObservacionGuiso = null
            });

            MessageBox.Show($"✅ Agregado: {descripcion}\n💰 ${subtotal:F2}", 
                "Producto agregado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

    // ============================================================
    // FLUJO PARA PRODUCTOS UNITARIOS (Bebidas y otros)
    // ============================================================
    else
    {
        // ✅ PRODUCTOS QUE NO REQUIEREN MASA NI GUISO (bebidas, etc.)
        string nombreCompleto = producto;

        _db.AgregarDetalle(new DetalleOrden
        {
            IdOrden = _ordenActiva.IdOrden,
            ProductoNombre = nombreCompleto,
            TipoMasa = null,
            OpcionMaiz = null,
            Guiso = null,
            Cantidad = cantidadMultiplicador,
            PrecioUnitario = precioBase,
            Subtotal = precioBase * cantidadMultiplicador,
            Observacion = null,
            GrupoPlato = null,
            ProductoPadreId = null,
            ObservacionGuiso = null
        });
    }

    _ordenActiva.Detalles = _db.ObtenerDetallesDeOrden(_ordenActiva.IdOrden);
    RefrescarTicket();
    RefrescarEstadoMesas();
    nudCantidad.Value = 1;
}
       private void RefrescarTicket()
{
     ActualizarIndicadorImpresiones();
    dgvTicket.Rows.Clear();
    if (_ordenActiva == null) return;

    // ============================================================
    // 1. MOSTRAR NOTA GLOBAL (si existe)
    // ============================================================
    if (!string.IsNullOrEmpty(_ordenActiva.NotaGlobal))
    {
        int rowIndex = dgvTicket.Rows.Add();
        dgvTicket.Rows[rowIndex].Cells["Descripcion"].Value = $"📌 NOTA: {_ordenActiva.NotaGlobal}";
        dgvTicket.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 220);
        dgvTicket.Rows[rowIndex].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Italic);
        dgvTicket.Rows[rowIndex].Cells["Descripcion"].Tag = "nota";
    }

    // ============================================================
    // 2. AGRUPAR POR GRUPO PLATO
    // ============================================================
    var grupos = _ordenActiva.Detalles
        .GroupBy(d => d.GrupoPlato ?? int.MaxValue)
        .OrderBy(g => g.Key)
        .ToList();

    bool primerGrupo = true;

    foreach (var grupo in grupos)
    {
        int? numeroPlato = grupo.Key == int.MaxValue ? null : grupo.Key;

        // 2.1 Mostrar separador de grupo
        if (numeroPlato.HasValue)
        {
            // ✅ Espacio entre grupos de plato
            if (!primerGrupo)
            {
                int blankRow = dgvTicket.Rows.Add();
                dgvTicket.Rows[blankRow].Cells["Descripcion"].Value = "";
                dgvTicket.Rows[blankRow].Height = 8;
            }
            primerGrupo = false;

            int rowIndex = dgvTicket.Rows.Add();
            dgvTicket.Rows[rowIndex].Cells["Descripcion"].Value = $"=== PLATO {numeroPlato} ===";
            dgvTicket.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 150);
            dgvTicket.Rows[rowIndex].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        }

        bool primerProductoEnGrupo = true;

        // 2.2 Recorrer cada producto del grupo
        foreach (var d in grupo)
        {
            // ✅ Espacio ENTRE productos (NO entre producto y sus guisos)
            if (!primerProductoEnGrupo)
            {
                int blankRow = dgvTicket.Rows.Add();
                dgvTicket.Rows[blankRow].Cells["Descripcion"].Value = "";
                dgvTicket.Rows[blankRow].Height = 10;  // ← Aumentado a 10px para mejor visibilidad
            }
            primerProductoEnGrupo = false;

            // ============================================================
            // 2.3 DIVIDIR PRODUCTO Y GUISOS
            // ============================================================
            string[] lineas = d.ProductoNombre.Split('\n');
            string productoLinea = lineas[0];

            // 2.3.1 PRODUCTO PRINCIPAL
            int rowIndex = dgvTicket.Rows.Add(
                d.IdDetalle,
                productoLinea,
                d.Cantidad,
                d.PrecioUnitario,
                d.Subtotal,
                d.GrupoPlato.HasValue ? d.GrupoPlato.ToString() : ""
            );

            // 2.3.2 OBSERVACIÓN DEL PRODUCTO (📝)
            if (!string.IsNullOrEmpty(d.Observacion))
            {
                int obsRow = dgvTicket.Rows.Add(
                    null,
                    $"  📝 {d.Observacion}",
                    null,
                    null,
                    null,
                    d.GrupoPlato.HasValue ? d.GrupoPlato.ToString() : ""
                );
                dgvTicket.Rows[obsRow].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 220);
                dgvTicket.Rows[obsRow].DefaultCellStyle.Font = new Font("Segoe UI", 8, FontStyle.Italic);
            }

            // 2.3.3 GUISOS Y SUS OBSERVACIONES
            for (int i = 1; i < lineas.Length; i++)
            {
                if (!string.IsNullOrEmpty(lineas[i]))
                {
                    string guisoLinea = lineas[i];
                    
                    // Buscar si este guiso tiene observación específica
                    var guisoDetalle = _ordenActiva.Detalles
                        .FirstOrDefault(g => g.Guiso != null && 
                            g.Guiso.Contains(guisoLinea.Replace(" (", " (")));

                    // Agregar el guiso
                    int guisoRow = dgvTicket.Rows.Add(
                        null,
                        $"  {guisoLinea}",
                        null,
                        null,
                        null,
                        d.GrupoPlato.HasValue ? d.GrupoPlato.ToString() : ""
                    );
                    dgvTicket.Rows[guisoRow].DefaultCellStyle.BackColor = Color.FromArgb(240, 240, 255);
                    dgvTicket.Rows[guisoRow].DefaultCellStyle.Font = new Font("Segoe UI", 8, FontStyle.Italic);

                    // OBSERVACIÓN DEL GUISO (📝 con sangría extra)
                    if (guisoDetalle != null && !string.IsNullOrEmpty(guisoDetalle.ObservacionGuiso))
                    {
                        int obsGuisoRow = dgvTicket.Rows.Add(
                            null,
                            $"    📝 {guisoDetalle.ObservacionGuiso}",
                            null,
                            null,
                            null,
                            d.GrupoPlato.HasValue ? d.GrupoPlato.ToString() : ""
                        );
                        dgvTicket.Rows[obsGuisoRow].DefaultCellStyle.BackColor = Color.FromArgb(255, 240, 200);
                        dgvTicket.Rows[obsGuisoRow].DefaultCellStyle.Font = new Font("Segoe UI", 8, FontStyle.Italic);
                    }
                }
            }
        }
    }

    // ============================================================
    // 3. CALCULAR TOTALES
    // ============================================================
    var resultado = PromoCalculator.CalcularTotalConPromociones(_ordenActiva.Detalles);

    lblSubtotal.Text = $"${resultado.TotalBruto:F2}";
    lblDescuento.Text = resultado.Descuento > 0 ? $"-${resultado.Descuento:F2}" : "$0.00";
    lblTotal.Text = $"${resultado.TotalConPromo:F2}";
    lblPromoInfo.Text = resultado.PaquetesAplicados > 0 ? resultado.MensajeDesglose : "";

    // ============================================================
    // 4. MOSTRAR NOTA GLOBAL EN lblPromoInfo (si no está ya)
    // ============================================================
    if (!string.IsNullOrEmpty(_ordenActiva.NotaGlobal))
    {
        if (!lblPromoInfo.Text.Contains("📌 NOTA:"))
        {
            lblPromoInfo.Text += string.IsNullOrEmpty(lblPromoInfo.Text) ?
                $"📌 NOTA: {_ordenActiva.NotaGlobal}" :
                $" | 📌 NOTA: {_ordenActiva.NotaGlobal}";
        }
    }
}
// ============================================================
// EVENTO PARA ELIMINAR NOTA GLOBAL
// ============================================================
private void BtnEliminarNotaGlobal_Click(object? sender, EventArgs e)
{
    if (_ordenActiva == null)
    {
        MessageBox.Show("⚠️ Primero selecciona una mesa o servicio.", "Aviso");
        return;
    }

    if (string.IsNullOrEmpty(_ordenActiva.NotaGlobal))
    {
        MessageBox.Show("📌 No hay nota global para eliminar.", "Aviso");
        return;
    }

    if (MessageBox.Show("¿Eliminar la nota global del ticket?", "Confirmar", 
        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
    {
        _db.ActualizarNotaGlobal(_ordenActiva.IdOrden, "");
        _ordenActiva.NotaGlobal = "";
        txtNotaGlobal.Clear();
        RefrescarTicket();
        MessageBox.Show("✅ Nota global eliminada.", "Éxito", 
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
        private void BtnEliminarLinea_Click(object? sender, EventArgs e)
{
    if (_ordenActiva == null || dgvTicket.SelectedRows.Count == 0) return;

    int idDetalle = Convert.ToInt32(dgvTicket.SelectedRows[0].Cells["IdDetalle"].Value);
    
    // ✅ Verificar si el producto tiene guisos asociados
    var guisosDelProducto = _ordenActiva.Detalles
        .Where(d => d.ProductoPadreId == idDetalle)
        .ToList();

    string mensaje = "¿Eliminar esta línea?";
    if (guisosDelProducto.Any())
    {
        mensaje = $"¿Eliminar este producto y sus {guisosDelProducto.Count} guisos asociados?";
    }

    if (MessageBox.Show(mensaje, "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

    // ✅ Eliminar los guisos primero
    foreach (var guiso in guisosDelProducto)
    {
        if (guiso.IdDetalle.HasValue)
        {
            _db.EliminarDetalle(guiso.IdDetalle.Value, _ordenActiva.IdOrden);
        }
    }

    // ✅ Eliminar el producto principal
    _db.EliminarDetalle(idDetalle, _ordenActiva.IdOrden);

    _ordenActiva.Detalles = _db.ObtenerDetallesDeOrden(_ordenActiva.IdOrden);
    RefrescarTicket();
    RefrescarEstadoMesas();
}

 private void BtnImprimirPreTicket_Click(object? sender, EventArgs e)
{
    if (_ordenActiva == null) return;
    int idOrden = _ordenActiva.IdOrden;   // ✅ NUEVA

    var resultado = PromoCalculator.CalcularTotalConPromociones(_ordenActiva.Detalles);
    string ticket = GenerarTextoTicket(_ordenActiva, resultado, esPreTicket: true);
    
    // ✅ ABRIR CAJÓN ANTES DE IMPRIMIR PRE-TICKET
    try
    {
        if (_cashDrawer != null)
        {
            bool cajonAbierto = _cashDrawer.AbrirCajon();
            if (cajonAbierto)
            {
                System.Threading.Thread.Sleep(500);
            }
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"Aviso: No se pudo abrir el cajón: {ex.Message}");
    }
    
    using var preview = new FormTicketPreview(ticket);
    preview.ShowDialog();
    if (preview.Impreso)            // ✅ NUEVA
        RegistrarImpresion(idOrden); // ✅ NUEVA
}

private void CargarImpresionesDelDia()
{
    _db.PurgarImpresionesAnteriores();
    _impresionesPorOrden.Clear();
    _primeraImpresionPorOrden.Clear();
    _ordenesAvisadas.Clear();

    foreach (var r in _db.ObtenerImpresionesDelDia())
    {
        _impresionesPorOrden[r.IdOrden] = r.Cantidad;
        _primeraImpresionPorOrden[r.IdOrden] = r.Primera;
        if (r.Avisada) _ordenesAvisadas.Add(r.IdOrden);
    }
}

private void GuardarImpresion(int idOrden)
{
    _db.GuardarImpresion(
        idOrden,
        _impresionesPorOrden.GetValueOrDefault(idOrden),
        _primeraImpresionPorOrden[idOrden],
        _ordenesAvisadas.Contains(idOrden));
}

private void LimpiarSeguimientoImpresion(int idOrden)
{
    _impresionesPorOrden.Remove(idOrden);
    _primeraImpresionPorOrden.Remove(idOrden);
    _ordenesAvisadas.Remove(idOrden);
    _db.EliminarImpresion(idOrden);
}

// En ConfigurarDataGridView o en el constructor, después de InitializeComponent()

private void ConfigurarControlesTouch()
{
    // ============================================================
    // CONFIGURAR CONTROLES PARA PANTALLA TÁCTIL
    // ============================================================
    
    // 1. ComboBox de Productos - MÁS GRANDE
    if (cboProducto != null)
    {
        cboProducto.DropDownHeight = 300;  // Más opciones visibles
        cboProducto.Height = 45;
        cboProducto.Font = new Font("Segoe UI", 13);
        cboProducto.IntegralHeight = false;
    }

    // 2. ComboBox de Masa
    if (cboMasa != null)
    {
        cboMasa.Height = 45;
        cboMasa.Font = new Font("Segoe UI", 13);
    }

    // 3. ComboBox de Opción Maíz
    if (cboOpcionMaiz != null)
    {
        cboOpcionMaiz.Height = 45;
        cboOpcionMaiz.Font = new Font("Segoe UI", 13);
    }

    // 4. ComboBox de Guiso
    if (cboGuiso != null)
    {
        cboGuiso.DropDownHeight = 300;
        cboGuiso.Height = 45;
        cboGuiso.Font = new Font("Segoe UI", 13);
        cboGuiso.IntegralHeight = false;
    }

    // 5. NumericUpDown Cantidad - MÁS GRANDE
    if (nudCantidad != null)
    {
        nudCantidad.Height = 45;
        nudCantidad.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        nudCantidad.Width = 100;
    }

    // 6. Labels - MÁS GRANDES
    var labels = new[] { lblProducto, lblMasa, lblOpcionMaiz, lblGuiso, lblCantidad };
    foreach (var lbl in labels)
    {
        if (lbl != null)
        {
            lbl.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lbl.Height = 35;
        }
    }

    // 7. Botón Agregar - MÁS GRANDE
    if (btnAgregarProducto != null)
    {
        btnAgregarProducto.Height = 65;
        btnAgregarProducto.Font = new Font("Segoe UI", 14, FontStyle.Bold);
    }

    // 8. Preview de precio - MÁS GRANDE
    if (lblPrecioPreview != null)
    {
        lblPrecioPreview.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        lblPrecioPreview.Height = 50;
    }
}

// Comandos ESC/POS para la impresora térmica

        // ── [PUNTO 1] GESTIÓN DE COBRO CON AUDITORÍA DE CAJA CHICA ($1,000) ──
private void BtnCobrar_Click(object? sender, EventArgs e)
{
    if (_ordenActiva == null || _ordenActiva.Detalles.Count == 0) return;
 
    var resultado = PromoCalculator.CalcularTotalConPromociones(_ordenActiva.Detalles);
 
    using var dlgCobro = new FormCobro(resultado.TotalConPromo);
    if (dlgCobro.ShowDialog() != DialogResult.OK) return;
 
    // 1. Guardar en BD (✅ ahora incluye monto recibido y cambio)
    _db.CobrarOrden(_ordenActiva.IdOrden, resultado.TotalConPromo,
                resultado.Descuento, dlgCobro.MetodoPago,
                dlgCobro.MontoRecibido, dlgCobro.CambioCalculado,
                dlgCobro.MontoEfectivo, dlgCobro.MontoTarjeta, dlgCobro.MontoTransferencia); // ✅ NUEVO


    // 2. Alerta caja chica (solo efectivo) — sin cambios
    decimal montoEfectivo = dlgCobro.EsPagoDividido
        ? dlgCobro.MontoEfectivo
        : (dlgCobro.MetodoPago.Equals("Efectivo", StringComparison.OrdinalIgnoreCase)
            ? resultado.TotalConPromo : 0m);
 
    if (montoEfectivo > 0)
    {
        _acumuladoCajaChica += montoEfectivo;
        if (_acumuladoCajaChica >= 1000m)
        {
            decimal remanente = _acumuladoCajaChica % 1000m;
            MessageBox.Show(
                $"⚠️ ── ALERTA DE CORTE PARCIAL (Caja Chica) ── ⚠️\n\n" +
                $"Se ha alcanzado un acumulado físico de: ${_acumuladoCajaChica:F2}\n" +
                $"Por seguridad, retire $1,000.00 de la caja chica de inmediato.\n\n" +
                $"El contador de seguridad se reiniciará.",
                "Retiro de Seguridad Obligatorio",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _acumuladoCajaChica = remanente;
        }
    }
 
    // 3. Generar ticket (✅ ahora pasa montoRecibido y cambio)
    bool incluyeTarjeta = dlgCobro.EsPagoDividido
        ? dlgCobro.MontoTarjeta > 0
        : dlgCobro.MetodoPago.Equals("Tarjeta", StringComparison.OrdinalIgnoreCase);
 
    string ticket;
    if (incluyeTarjeta)
{
    decimal baseComision = dlgCobro.EsPagoDividido ? dlgCobro.MontoTarjeta : resultado.TotalConPromo;
    decimal comision = baseComision * 0.05m;
    ticket = GenerarTextoTicketConComision(_ordenActiva, resultado, comision, dlgCobro.MetodoPago,
                                            dlgCobro.MontoRecibido, dlgCobro.CambioCalculado,
                                            dlgCobro.MontoEfectivoEntregado, dlgCobro.MontoTarjeta, dlgCobro.MontoTransferencia); // ✅ CAMBIO
}
else
{
    ticket = GenerarTextoTicket(_ordenActiva, resultado, esPreTicket: false,
                                 metodoPago: dlgCobro.MetodoPago,
                                 montoRecibido: dlgCobro.MontoRecibido,
                                 cambio: dlgCobro.CambioCalculado,
                                 montoEfectivo: dlgCobro.MontoEfectivoEntregado, // ✅ CAMBIO
                                 montoTarjeta: dlgCobro.MontoTarjeta,
                                 montoTransferencia: dlgCobro.MontoTransferencia);
}
 
    ImprimirTicket(ticket);
 
    // 4. Limpiar — sin cambios
    _ordenActiva      = null;
    dgvTicket.Rows.Clear();
    lblMesaActiva.Text      = "Selecciona una mesa del panel izquierdo";
    lblMesaActiva.ForeColor = Color.Gray;
    lblSubtotal.Text  = "$0.00";
    lblDescuento.Text = "$0.00";
    lblTotal.Text     = "$0.00";
    lblPromoInfo.Text = "";
 
    RefrescarEstadoMesas();
}

 protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            
            try
            {
                if (_cashDrawer != null)
                {
                    _cashDrawer.CerrarPuertoSerial();
                    System.Diagnostics.Debug.WriteLine("✅ Puerto del cajón cerrado correctamente");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"⚠️ Error al cerrar puerto: {ex.Message}");
            }
        }

private void DetectarYConfigurarCajon()
{
    try
    {
        string[] puertos = CashDrawerHelper.ObtenerPuertosDisponibles();
        
        if (puertos.Length == 0)
        {
            System.Diagnostics.Debug.WriteLine("❌ No hay puertos seriales disponibles");
            return;
        }
 
        // Intentar con el primer puerto disponible
        string puertoDetectado = puertos[0];
        System.Diagnostics.Debug.WriteLine($"✅ Puerto detectado: {puertoDetectado}");
        
        _cashDrawer = new CashDrawerHelper(puertoDetectado, 9600);
        
        // Prueba rápida
        bool exito = _cashDrawer.AbrirCajon();
        if (exito)
        {
            MessageBox.Show($"✅ Cajón configurado correctamente en puerto {puertoDetectado}", "Éxito");
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show($"❌ Error al configurar cajón: {ex.Message}", "Error");
    }
}
private void ImprimirTicket(string ticketTexto)
{
    try
    {
        string printerName = RawPrinterHelper.GetDefaultPrinter();

        if (string.IsNullOrEmpty(printerName))
        {
            MessageBox.Show("No se encontró una impresora predeterminada.", "Error");
            return;
        }

        bool success = RawPrinterHelper.PrintRaw(printerName, ticketTexto);

        if (success)
        {
            MessageBox.Show("✅ Ticket enviado a la impresora correctamente.", "Éxito");
        }
        else
        {
            MessageBox.Show("❌ Error al enviar el ticket.", "Error");
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show($"❌ Error: {ex.Message}", "Error");
    }
}
        // ── [PUNTO 2] CORTE DE CAJA TOTALMENTE DESGLOSADO (GENERAL, COMIDAS Y BEBIDAS) ──
       private void BtnCorteDeCaja_Click(object? sender, EventArgs e)
{
    try
    {
        // 1. Mostrar la bitácora detallada
        MostrarHistorialDetalladoDelDia();

        // 2. Obtener datos de ventas del día
        var (totalNeto, numOrdenes, totalDescuentos) = _db.ObtenerVentasDelDia(DateTime.Today);
        var (totalEfectivo, totalTarjeta, totalTransferencia, totalOtros) = _db.ObtenerVentasPorMetodoPago(DateTime.Today);

        decimal totalComidas = 0m;
        decimal totalBebidas = 0m;
        decimal totalEnvios = 0m;

        var todasLasOrdenesDelDia = _db.ObtenerHistorialCompletoVentas(DateTime.Today);
        
        foreach (var ord in todasLasOrdenesDelDia)
        {
            var detalles = _db.ObtenerDetallesDeOrden(ord.IdOrden);
            foreach (var d in detalles)
            {
                string prod = d.ProductoNombre.ToLower();
                
                if (prod.Contains("cargo por envío"))
                {
                    totalEnvios += d.Subtotal;
                }
                else if (prod.Contains("café") || prod.Contains("frutsi") || 
                         prod.Contains("bebida") || prod.Contains("cola") || 
                         prod.Contains("jugo") || prod.Contains("600ml") || 
                         prod.Contains("2.5l") || prod.Contains("355ml") || 
                         prod.Contains("500ml"))
                {
                    totalBebidas += d.Subtotal;
                }
                else
                {
                    totalComidas += d.Subtotal;
                }
            }
        }

        // Aplicar descuentos
        totalComidas -= totalDescuentos;
        if (totalComidas < 0) totalComidas = 0;

        decimal totalGeneral = totalComidas + totalBebidas + totalEnvios;

        // ============================================================
        // CONSTRUIR MENSAJE CON DESGLOSE COMPLETO
        // ============================================================
        string mensaje = $"═════════════════════════════════════\n" +
                         $"   CORTE DE CAJA GENERAL — {DateTime.Today:dd/MM/yyyy}\n" +
                         $"═════════════════════════════════════\n\n" +
                         $"  Órdenes cerradas hoy:    {numOrdenes}\n" +
                         $"  Descuentos aplicados:    ${totalDescuentos:F2}\n" +
                         $"  ───────────────────────────────────\n" +
                         $"  📂 DESGLOSE POR VENTAS:\n" +
                         $"  🍔 Total Comidas:        ${totalComidas:F2}\n" +
                         $"  🥤 Total Bebidas:        ${totalBebidas:F2}\n" +
                         $"  🛵 Total Envíos:         ${totalEnvios:F2}\n" +
                         $"  ───────────────────────────────────\n" +
                         $"  💰 TOTAL GENERAL DEL DÍA:  ${totalGeneral:F2}\n" +
                         $"  ───────────────────────────────────\n" +
                         $"  💳 DESGLOSE POR PAGO:\n" +
                         $"  💵 Efectivo:              ${totalEfectivo:F2}\n" +
                         $"  💳 Tarjeta:               ${totalTarjeta:F2}\n" +
                         $"  📱 Transferencia:         ${totalTransferencia:F2}\n";

        // Si hay otros métodos de pago, mostrarlos
        if (totalOtros > 0)
        {
            mensaje += $"  🔄 Otros:                 ${totalOtros:F2}\n";
        }

        mensaje += $"  ───────────────────────────────────\n" +
                   $"  ✅ TOTAL POR PAGOS:        ${(totalEfectivo + totalTarjeta + totalTransferencia + totalOtros):F2}\n" +
                   $"═════════════════════════════════════";

        MessageBox.Show(mensaje, "📊 Reporte de Cierre de Caja", 
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    catch (Exception ex)
    {
        MessageBox.Show($"❌ Error al generar el corte de caja: {ex.Message}", 
            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
        

        // ── [PUNTO 4] PANTALLA AUXILIAR DE MONITOREO DE PEDIDOS (3 SECCIONES) ──
        private void MostrarSeccionPedidos()
        {
            using (Form frmMonitor = new Form())
            {
                frmMonitor.Text = "Control y Auditoría de Pedidos Activos";
                frmMonitor.Size = new Size(700, 500);
                frmMonitor.StartPosition = FormStartPosition.CenterParent;

                TabControl tc = new TabControl { Dock = DockStyle.Fill };
                TabPage tabMesas = new TabPage { Text = "🪑 En Mesas" };
                TabPage tabLlevar = new TabPage { Text = "🛍 Para Llevar" };
                TabPage tabDomicilio = new TabPage { Text = "🛵 A Domicilio" };

                ListBox lstMesas = new ListBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 10f) };
                ListBox lstLlevar = new ListBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 10f) };
                ListBox lstDom = new ListBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 10f) };

                tabMesas.Controls.Add(lstMesas);
                tabLlevar.Controls.Add(lstLlevar);
                tabDomicilio.Controls.Add(lstDom);
                tc.TabPages.AddRange(new[] { tabMesas, tabLlevar, tabDomicilio });
                frmMonitor.Controls.Add(tc);

                var activos = _db.ObtenerOrdenesAbiertas();
                foreach (var o in activos)
                {
                    string info = $"Orden #{o.IdOrden} | Total: ${o.Total:F2} | Hora: {o.HoraApertura:HH:mm}";
                    if (o.NumeroMesa.StartsWith("Mesa", StringComparison.OrdinalIgnoreCase)) lstMesas.Items.Add(o.NumeroMesa + " -> " + info);
                    else if (o.NumeroMesa.StartsWith("Para Llevar", StringComparison.OrdinalIgnoreCase)) lstLlevar.Items.Add(info);
                    else lstDom.Items.Add(o.NumeroMesa + " -> " + info);
                }

                frmMonitor.ShowDialog();
            }
        }



private static string GenerarTextoTicket(Orden orden, ResultadoPromo promo, bool esPreTicket,
                                          string metodoPago = "Efectivo",
                                          decimal montoRecibido = 0m, decimal cambio = 0m,
                                          decimal montoEfectivo = 0m, decimal montoTarjeta = 0m, decimal montoTransferencia = 0m)
{
    var sb = new System.Text.StringBuilder();

    sb.AppendLine("==============================");
    sb.AppendLine("    TACOS EL REMOLQUE");
    sb.AppendLine("==============================");
    sb.AppendLine($"FOLIO: {orden.IdOrden}");
    sb.AppendLine($"FECHA: {DateTime.Now:dd/MM/yyyy HH:mm}");
    sb.AppendLine($"MESA: {orden.NumeroMesa}");

    if (!string.IsNullOrEmpty(metodoPago))
        sb.AppendLine($"PAGO: {metodoPago}");

    var partesPago = new System.Collections.Generic.List<string>();
    if (montoEfectivo      > 0) partesPago.Add($"Efvo ${montoEfectivo:F2}");
    if (montoTarjeta       > 0) partesPago.Add($"Tarj ${montoTarjeta:F2}");
    if (montoTransferencia > 0) partesPago.Add($"Trans ${montoTransferencia:F2}");

    if (partesPago.Count > 0)
        sb.AppendLine($"PAGO: {string.Join(" ", partesPago)}");

    if (cambio > 0.005m)
        sb.AppendLine($"CAMBIO:          ${cambio,8:F2}");

    if (!string.IsNullOrEmpty(orden.NotaGlobal))
    {
        string nota = $"NOTA: {orden.NotaGlobal}";
        if (nota.Length > 28) nota = nota.Substring(0, 25) + "...";
        sb.AppendLine(nota);
    }

    if (esPreTicket)
        sb.AppendLine("   *** PRE-TICKET ***");

    sb.AppendLine("------------------------------"); // 30
    sb.AppendLine("CANT PRODUCTO          TOTAL");    // ~30
    sb.AppendLine("------------------------------"); // 30

    var grupos = orden.Detalles
        .GroupBy(d => d.GrupoPlato ?? int.MaxValue)
        .OrderBy(g => g.Key)
        .ToList();

    bool primerGrupo = true;

    foreach (var grupo in grupos)
    {
        int? numeroPlato = grupo.Key == int.MaxValue ? null : grupo.Key;

        if (numeroPlato.HasValue)
        {
            if (!primerGrupo)
                sb.AppendLine("------------------------------");

            sb.AppendLine($"    === PLATO {numeroPlato} ===");
            primerGrupo = false;
        }

        bool primerProducto = true;

        foreach (var d in grupo)
        {
            if (!primerProducto)
            {
                sb.AppendLine("");
            }
            primerProducto = false;

            string[] lineas = d.ProductoNombre.Split('\n');
            string productoLinea = lineas[0];

            if (productoLinea.Length > 16)
                productoLinea = productoLinea.Substring(0, 13) + "...";

            sb.AppendLine($"{d.Cantidad}x {productoLinea,-16} ${d.Subtotal,6:F2}");

            for (int i = 1; i < lineas.Length; i++)
            {
                if (!string.IsNullOrEmpty(lineas[i]))
                {
                    string guisoLinea = lineas[i];
                    if (guisoLinea.Length > 26)
                        guisoLinea = guisoLinea.Substring(0, 23) + "...";

                    sb.AppendLine($"  {guisoLinea}");
                }
            }

            if (!string.IsNullOrEmpty(d.Observacion))
            {
                string obsLinea = d.Observacion;
                if (obsLinea.Length > 24)
                    obsLinea = obsLinea.Substring(0, 21) + "...";
                sb.AppendLine($"  📝 {obsLinea}");
            }

            if (!string.IsNullOrEmpty(d.ObservacionGuiso))
            {
                string obsGuisoLinea = d.ObservacionGuiso;
                if (obsGuisoLinea.Length > 22)
                    obsGuisoLinea = obsGuisoLinea.Substring(0, 19) + "...";
                sb.AppendLine($"      📝 {obsGuisoLinea}");
            }
        }
    }

    sb.AppendLine("");
    sb.AppendLine("------------------------------");
    sb.AppendLine($"Subtotal:        ${promo.TotalBruto,8:F2}");
    if (promo.Descuento > 0)
        sb.AppendLine($"Descuentos:     -${promo.Descuento,7:F2}");
    sb.AppendLine($"TOTAL NETO:      ${promo.TotalConPromo,8:F2}");
    sb.AppendLine("==============================");
    sb.AppendLine("  ¡Gracias por su preferencia!");
    sb.AppendLine("==============================");

    return sb.ToString();
}



private static string GenerarTextoTicketConComision(Orden orden, ResultadoPromo promo, decimal comision,
                                                     string metodoPago = "Tarjeta",
                                                     decimal montoRecibido = 0m, decimal cambio = 0m,
                                                     decimal montoEfectivo = 0m, decimal montoTarjeta = 0m, decimal montoTransferencia = 0m)
{
    var sb = new System.Text.StringBuilder();

    sb.AppendLine("==============================");
    sb.AppendLine("    TACOS EL REMOLQUE");
    sb.AppendLine("==============================");
    sb.AppendLine($"FOLIO: {orden.IdOrden}");
    sb.AppendLine($"FECHA: {DateTime.Now:dd/MM/yyyy HH:mm}");
    sb.AppendLine($"MESA: {orden.NumeroMesa}");
    sb.AppendLine($"PAGO: {metodoPago}");

    var partesPago = new System.Collections.Generic.List<string>();
    if (montoEfectivo      > 0) partesPago.Add($"Efvo ${montoEfectivo:F2}");
    if (montoTarjeta       > 0) partesPago.Add($"Tarj ${montoTarjeta:F2}");
    if (montoTransferencia > 0) partesPago.Add($"Trans ${montoTransferencia:F2}");

    if (partesPago.Count > 0)
        sb.AppendLine($"PAGO: {string.Join(" ", partesPago)}");

    if (cambio > 0.005m)
        sb.AppendLine($"CAMBIO:          ${cambio,8:F2}");

    if (!string.IsNullOrEmpty(orden.NotaGlobal))
    {
        string nota = $"NOTA: {orden.NotaGlobal}";
        if (nota.Length > 28) nota = nota.Substring(0, 25) + "...";
        sb.AppendLine(nota);
    }

    sb.AppendLine("------------------------------");
    sb.AppendLine("CANT PRODUCTO          TOTAL");
    sb.AppendLine("------------------------------");

    var grupos = orden.Detalles
        .GroupBy(d => d.GrupoPlato ?? int.MaxValue)
        .OrderBy(g => g.Key)
        .ToList();

    bool primerGrupo = true;

    foreach (var grupo in grupos)
    {
        int? numeroPlato = grupo.Key == int.MaxValue ? null : grupo.Key;

        if (numeroPlato.HasValue)
        {
            if (!primerGrupo)
                sb.AppendLine("------------------------------");

            sb.AppendLine($"    === PLATO {numeroPlato} ===");
            primerGrupo = false;
        }

        bool primerProducto = true;

        foreach (var d in grupo)
        {
            if (!primerProducto)
            {
                sb.AppendLine("");
            }
            primerProducto = false;

            string[] lineas = d.ProductoNombre.Split('\n');
            string productoLinea = lineas[0];

            if (productoLinea.Length > 16)
                productoLinea = productoLinea.Substring(0, 13) + "...";

            sb.AppendLine($"{d.Cantidad}x {productoLinea,-16} ${d.Subtotal,6:F2}");

            for (int i = 1; i < lineas.Length; i++)
            {
                if (!string.IsNullOrEmpty(lineas[i]))
                {
                    string guisoLinea = lineas[i];
                    if (guisoLinea.Length > 26)
                        guisoLinea = guisoLinea.Substring(0, 23) + "...";
                    sb.AppendLine($"  {guisoLinea}");
                }
            }

            if (!string.IsNullOrEmpty(d.Observacion))
            {
                string obsLinea = d.Observacion;
                if (obsLinea.Length > 24)
                    obsLinea = obsLinea.Substring(0, 21) + "...";
                sb.AppendLine($"  📝 {obsLinea}");
            }

            if (!string.IsNullOrEmpty(d.ObservacionGuiso))
            {
                string obsGuisoLinea = d.ObservacionGuiso;
                if (obsGuisoLinea.Length > 22)
                    obsGuisoLinea = obsGuisoLinea.Substring(0, 19) + "...";
                sb.AppendLine($"      📝 {obsGuisoLinea}");
            }
        }
    }

    sb.AppendLine("");
    sb.AppendLine("------------------------------");
    sb.AppendLine($"Subtotal:        ${promo.TotalBruto,8:F2}");
    if (promo.Descuento > 0)
        sb.AppendLine($"Descuentos:     -${promo.Descuento,7:F2}");

    decimal totalFinal = promo.TotalConPromo + comision;

    sb.AppendLine($"Comisión:        ${comision,8:F2}");
    sb.AppendLine("------------------------------");
    sb.AppendLine($"TOTAL NETO:      ${totalFinal,8:F2}");
    sb.AppendLine("==============================");
    sb.AppendLine("  ¡Gracias por su preferencia!");
    sb.AppendLine("==============================");

    return sb.ToString();
}

// ============================================================
// MÉTODO PARA DIVIDIR TEXTO EN LÍNEAS (IMPRESORA 58mm)
// ============================================================
private static List<string> SplitText(string texto, int maxLength)
{
    var lines = new List<string>();
    if (string.IsNullOrEmpty(texto)) return lines;
    
    // Si el texto ya es corto, devolverlo como una sola línea
    if (texto.Length <= maxLength)
    {
        lines.Add(texto);
        return lines;
    }
    
    // Dividir por palabras
    var words = texto.Split(' ');
    var currentLine = "";
    
    foreach (var word in words)
    {
        // Si la palabra es más larga que maxLength, forzar corte
        if (word.Length > maxLength)
        {
            if (!string.IsNullOrEmpty(currentLine))
            {
                lines.Add(currentLine);
                currentLine = "";
            }
            // Dividir la palabra larga en partes
            for (int i = 0; i < word.Length; i += maxLength)
            {
                int length = Math.Min(maxLength, word.Length - i);
                lines.Add(word.Substring(i, length));
            }
            continue;
        }
        
        // Verificar si la palabra cabe en la línea actual
        if ((currentLine + " " + word).Length <= maxLength)
        {
            currentLine += (currentLine.Length > 0 ? " " : "") + word;
        }
        else
        {
            if (!string.IsNullOrEmpty(currentLine))
                lines.Add(currentLine);
            currentLine = word;
        }
    }
    
    if (!string.IsNullOrEmpty(currentLine))
        lines.Add(currentLine);
    
    return lines;
}
        
// ============================================================
// EVENTOS PARA COMENTARIOS - AGREGAR ESTO
// ============================================================

private void BtnAgregarObservacion_Click(object? sender, EventArgs e)
{
    if (_ordenActiva == null)
    {
        MessageBox.Show("⚠️ Primero selecciona una mesa o servicio.", "Aviso", 
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    if (string.IsNullOrWhiteSpace(txtObservacionProducto.Text))
    {
        MessageBox.Show("✏️ Escribe un comentario primero.", "Aviso", 
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    if (dgvTicket.SelectedRows.Count == 0)
    {
        MessageBox.Show("📌 Selecciona un producto del ticket para agregar el comentario.", "Aviso", 
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    int idDetalle = Convert.ToInt32(dgvTicket.SelectedRows[0].Cells["IdDetalle"].Value);
    string comentario = txtObservacionProducto.Text.Trim();

    // Actualizar en la base de datos
    _db.ActualizarObservacionDetalle(idDetalle, comentario);

    // Recargar la orden para reflejar los cambios
    _ordenActiva.Detalles = _db.ObtenerDetallesDeOrden(_ordenActiva.IdOrden);
    RefrescarTicket();

    txtObservacionProducto.Clear();
    MessageBox.Show("✅ Comentario agregado al producto.", "Éxito", 
        MessageBoxButtons.OK, MessageBoxIcon.Information);
}


private void BtnGuardarNotaGlobal_Click(object? sender, EventArgs e)
{
    if (_ordenActiva == null)
    {
        MessageBox.Show("⚠️ Primero selecciona una mesa o servicio.", "Aviso", 
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    if (string.IsNullOrWhiteSpace(txtNotaGlobal.Text))
    {
        MessageBox.Show("✏️ Escribe una nota primero.", "Aviso", 
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    // Guardar en la base de datos
    _db.ActualizarNotaGlobal(_ordenActiva.IdOrden, txtNotaGlobal.Text.Trim());

    // Guardar en la orden activa
    _ordenActiva.NotaGlobal = txtNotaGlobal.Text.Trim();

    txtNotaGlobal.Clear();
    RefrescarTicket();
    
    MessageBox.Show("✅ Nota global guardada.", "Éxito", 
        MessageBoxButtons.OK, MessageBoxIcon.Information);
}
private void BtnAgregarRapido_Click(object? sender, EventArgs e)
{
    if (_ordenActiva == null)
    {
        MessageBox.Show("Primero selecciona una mesa o servicio.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    if (cboProductoRapido.SelectedItem == null)
    {
        MessageBox.Show("Por favor, seleccione un producto base.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    string producto = cboProductoRapido.SelectedItem.ToString() ?? "";
    if (string.IsNullOrEmpty(producto)) return;

    decimal precioBase = MENU.ContainsKey(producto) ? MENU[producto] : 0;
    int cantidad = (int)nudCantidadRapida.Value;

    string? guiso = REQUIEREN_GUISO.Contains(producto) ? cboGuiso.SelectedItem?.ToString() : null;
    if (REQUIEREN_GUISO.Contains(producto) && string.IsNullOrEmpty(guiso))
    {
        MessageBox.Show("Por favor, selecciona un guiso en el menú de guisos antes de agregar.", "Guiso Requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    string? masa = null;
    if (MASAS_PERMITIDAS.TryGetValue(producto, out var masas) && masas.Length > 0)
    {
        masa = masas[0];
    }

    string guisoConCantidad = string.IsNullOrEmpty(guiso) ? "" : $"{guiso} ({cantidad} pzas)";
    string nombreCompleto = string.IsNullOrEmpty(guisoConCantidad) ? producto : $"{producto}\n{guisoConCantidad}";

    _db.AgregarDetalle(new DetalleOrden
    {
        IdOrden = _ordenActiva.IdOrden,
        ProductoNombre = nombreCompleto,
        TipoMasa = masa,
        OpcionMaiz = null,
        Guiso = null,
        Cantidad = cantidad,
        PrecioUnitario = precioBase,
        Subtotal = precioBase * cantidad,
        Observacion = null,
        GrupoPlato = null,
        ProductoPadreId = null
    });

    _ordenActiva.Detalles = _db.ObtenerDetallesDeOrden(_ordenActiva.IdOrden);
    RefrescarTicket();
    RefrescarEstadoMesas();
    nudCantidadRapida.Value = 1;
}

// ============================================================
// APLICAR ESTILO TÁCTIL A TODOS LOS CONTROLES
// ============================================================
private void AplicarEstiloTouch()
{
    // 1. Botones de mesas
    foreach (var btn in btnMesas)
    {
        if (btn != null)
        {
            btn.Height = 75;
            btn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btn.Padding = new Padding(4);
        }
    }

    // 2. Botones de servicios (Para Llevar, Domicilio)
    if (btnParaLlevar != null)
    {
        btnParaLlevar.Height = 60;
        btnParaLlevar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
    }
    if (btnDomicilio != null)
    {
        btnDomicilio.Height = 60;
        btnDomicilio.Font = new Font("Segoe UI", 11, FontStyle.Bold);
    }

    // 3. Botones de acciones (Cobrar, Pre-Ticket, Eliminar, Corte)
    var botonesAccion = new[] { btnCobrar, btnImprimirPreTicket, btnEliminarLinea, 
                                btnCorteDeCaja };
    foreach (var btn in botonesAccion)
    {
        if (btn != null)
        {
            btn.Height = 55;
            btn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btn.Padding = new Padding(8, 4, 8, 4);
        }
    }

    // 4. Botón Agregar Producto
    if (btnAgregarProducto != null)
    {
        btnAgregarProducto.Height = 60;
        btnAgregarProducto.Font = new Font("Segoe UI", 13, FontStyle.Bold);
    }

    // 5. Botón Exportar Excel
    if (btnExportarExcel != null)
    {
        btnExportarExcel.Height = 50;
        btnExportarExcel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
    }

    // 6. DataGridView (filas más altas)
    if (dgvTicket != null)
    {
        dgvTicket.RowTemplate.Height = 38;
        dgvTicket.ColumnHeadersHeight = 45;
        dgvTicket.Font = new Font("Segoe UI", 10);
    }

    // 7. ComboBoxes
    var combos = new[] { cboProducto, cboMasa, cboOpcionMaiz, cboGuiso, cboProductoRapido };
    foreach (var combo in combos)
    {
        if (combo != null)
        {
            combo.Height = 38;
            combo.Font = new Font("Segoe UI", 11);
        }
    }

    // 8. NumericUpDown
    if (nudCantidad != null)
    {
        nudCantidad.Height = 38;
        nudCantidad.Font = new Font("Segoe UI", 13, FontStyle.Bold);
    }
    if (nudCantidadRapida != null)
    {
        nudCantidadRapida.Height = 38;
        nudCantidadRapida.Font = new Font("Segoe UI", 13, FontStyle.Bold);
    }

    // 9. TextBoxes
    var txts = new[] { txtObservacionProducto, txtNotaGlobal };
    foreach (var txt in txts)
    {
        if (txt != null)
        {
            txt.Height = 38;
            txt.Font = new Font("Segoe UI", 11);
        }
    }

    // 10. Labels de totales
    var labelsTotales = new[] { lblSubtotal, lblDescuento, lblTotal };
    foreach (var lbl in labelsTotales)
    {
        if (lbl != null)
        {
            lbl.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        }
    }
    if (lblTotal != null)
    {
        lblTotal.Font = new Font("Segoe UI", 20, FontStyle.Bold);
    }

    // 11. Label de mesa activa
    if (lblMesaActiva != null)
    {
        lblMesaActiva.Font = new Font("Segoe UI", 11, FontStyle.Italic);
    }
}

// ============================================================
// CLASE: PopupSelector - Ventana grande para seleccionar opciones
// ============================================================
public class PopupSelector : Form
{
    private ListBox listBox;
    private Button btnAceptar;
    private Button btnCancelar;
    private string? valorSeleccionado;

    public string? ValorSeleccionado => valorSeleccionado;

    public PopupSelector(string titulo, string[] opciones, string? seleccionActual = null)
    {
        this.Text = "";
        this.Size = new Size(500, 460);  // ✅ TAMAÑO MEDIANO (entre 450x400 y 550x520)
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = Color.White;
        this.Font = new Font("Segoe UI", 12f);

        // ── TableLayoutPanel principal ──
        TableLayoutPanel tlpPrincipal = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.White,
            Padding = new Padding(0)
        };

        // Filas: Título, ListBox, Botones
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));   // Título
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // ListBox
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));   // Botones

        // ── Fila 0: Título ──
        Panel pnlTitulo = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(52, 73, 94),
            Padding = new Padding(0)
        };

        Label lblTitulo = new Label
        {
            Text = titulo,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),  // ✅ TAMAÑO MEDIANO
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.FromArgb(52, 73, 94),
            Padding = new Padding(10)
        };
        pnlTitulo.Controls.Add(lblTitulo);

        // Línea divisoria
        Panel pnlDivisor = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 2,
            BackColor = Color.FromArgb(41, 128, 185)
        };
        pnlTitulo.Controls.Add(pnlDivisor);

        tlpPrincipal.Controls.Add(pnlTitulo, 0, 0);

        // ── Fila 1: ListBox ──
        Panel pnlListBox = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12, 10, 12, 10)
        };

        listBox = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 16f),  // ✅ TAMAÑO MEDIANO
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            IntegralHeight = false,
            ItemHeight = 44  // ✅ TAMAÑO MEDIANO
        };
        
        // Agregar opciones
        listBox.Items.Clear();
        foreach (var opcion in opciones)
            listBox.Items.Add(opcion);
            
        // Seleccionar el valor actual si existe
        if (!string.IsNullOrEmpty(seleccionActual))
        {
            int idx = listBox.FindStringExact(seleccionActual);
            if (idx >= 0) listBox.SelectedIndex = idx;
        }
        
        // Dibujo personalizado con resaltado AZUL
        listBox.DrawMode = DrawMode.OwnerDrawFixed;
        listBox.DrawItem += (s, e) => {
            e.DrawBackground();
            if (e.Index < 0 || e.Index >= listBox.Items.Count) return;
            
            string texto = listBox.Items[e.Index]?.ToString() ?? "";
            
            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            
            Color bgColor;
            Color textColor;
            
            if (isSelected)
            {
                bgColor = Color.FromArgb(41, 128, 185);
                textColor = Color.White;
            }
            else
            {
                bgColor = e.Index % 2 == 0 ? Color.White : Color.FromArgb(245, 245, 245);
                textColor = Color.FromArgb(40, 40, 40);
            }
            
            using (Brush bgBrush = new SolidBrush(bgColor))
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
            
            using (Pen pen = new Pen(Color.FromArgb(230, 230, 230)))
                e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
            
            using (Brush brush = new SolidBrush(textColor))
            {
                e.Graphics.DrawString(texto, new Font("Segoe UI", 16f), brush, 
                    e.Bounds.Left + 18, e.Bounds.Top + 8);
            }
            
            if (isSelected)
            {
                using (Brush checkBrush = new SolidBrush(Color.White))
                {
                    e.Graphics.DrawString("✓", new Font("Segoe UI", 18f, FontStyle.Bold), 
                        checkBrush, e.Bounds.Right - 45, e.Bounds.Top + 8);
                }
            }
        };
        
        pnlListBox.Controls.Add(listBox);
        tlpPrincipal.Controls.Add(pnlListBox, 0, 1);

        // ── Fila 2: Botones ──
        Panel pnlBotones = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(12, 10, 12, 10)
        };

        btnAceptar = new Button
        {
            Text = "✅ SELECCIONAR",
            Dock = DockStyle.Right,
            Width = 165,  // ✅ TAMAÑO MEDIANO
            Height = 48,  // ✅ TAMAÑO MEDIANO
            BackColor = Color.FromArgb(46, 125, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),  // ✅ TAMAÑO MEDIANO
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0)
        };
        btnAceptar.FlatAppearance.BorderSize = 0;
        btnAceptar.FlatAppearance.MouseOverBackColor = Color.FromArgb(56, 142, 60);
        btnAceptar.Click += (s, e) => {
            if (listBox.SelectedItem != null)
            {
                valorSeleccionado = listBox.SelectedItem.ToString();
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Selecciona una opción.", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };

        btnCancelar = new Button
        {
            Text = "❌ CANCELAR",
            Dock = DockStyle.Right,
            Width = 130,  // ✅ TAMAÑO MEDIANO
            Height = 48,  // ✅ TAMAÑO MEDIANO
            BackColor = Color.FromArgb(180, 180, 180),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),  // ✅ TAMAÑO MEDIANO
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0)
        };
        btnCancelar.FlatAppearance.BorderSize = 0;
        btnCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 200, 200);
        btnCancelar.Click += (s, e) => {
            this.DialogResult = DialogResult.Cancel;
        };

        pnlBotones.Controls.Add(btnAceptar);
        pnlBotones.Controls.Add(btnCancelar);
        tlpPrincipal.Controls.Add(pnlBotones, 0, 2);

        this.Controls.Add(tlpPrincipal);
        this.AcceptButton = btnAceptar;
    }

    public static string? Mostrar(string titulo, string[] opciones, string? seleccionActual = null)
    {
        using (var popup = new PopupSelector(titulo, opciones, seleccionActual))
        {
            if (popup.ShowDialog() == DialogResult.OK)
                return popup.ValorSeleccionado;
            return null;
        }
    }
}


// En el constructor o en ConfigurarEventos()
private void ConfigurarEventosPopup()
{
    // Click en Producto
    if (cboProducto != null)
    {
        cboProducto.Click += (s, e) => {
            // ✅ Convertir a string[] no nullable
            string[] opciones = MENU.Keys.Where(k => k != "Cargo por Envío").ToArray();
            AbrirPopupSelector(
                "Seleccionar Producto",
                opciones,
                cboProducto.SelectedItem?.ToString(),
                (valor) => {
                    if (!string.IsNullOrEmpty(valor))
                    {
                        cboProducto.SelectedItem = valor;
                        CboProducto_CambioSeleccion(s, e);
                    }
                }
            );
        };
    }

    // Click en Tipo de Masa
    if (cboMasa != null && cboMasa.Items.Count > 0)
    {
        cboMasa.Click += (s, e) => {
            if (cboMasa.Items.Count == 0) return;
            // ✅ Convertir a string[] no nullable usando OfType<string>()
            string[] opciones = cboMasa.Items.OfType<string>().ToArray();
            AbrirPopupSelector(
                "Seleccionar Tipo de Masa",
                opciones,
                cboMasa.SelectedItem?.ToString(),
                (valor) => {
                    if (!string.IsNullOrEmpty(valor))
                    {
                        cboMasa.SelectedItem = valor;
                        CboMasa_CambioSeleccion(s, e);
                    }
                }
            );
        };
    }

    // Click en Opción Maíz
    if (cboOpcionMaiz != null && cboOpcionMaiz.Items.Count > 0)
    {
        cboOpcionMaiz.Click += (s, e) => {
            if (cboOpcionMaiz.Items.Count == 0) return;
            // ✅ Convertir a string[] no nullable usando OfType<string>()
            string[] opciones = cboOpcionMaiz.Items.OfType<string>().ToArray();
            AbrirPopupSelector(
                "Seleccionar Opción Maíz",
                opciones,
                cboOpcionMaiz.SelectedItem?.ToString(),
                (valor) => {
                    if (!string.IsNullOrEmpty(valor))
                        cboOpcionMaiz.SelectedItem = valor;
                }
            );
        };
    }

    // Click en Guiso
    if (cboGuiso != null && cboGuiso.Items.Count > 0)
    {
        cboGuiso.Click += (s, e) => {
            if (cboGuiso.Items.Count == 0) return;
            // ✅ Convertir a string[] no nullable usando OfType<string>()
            string[] opciones = cboGuiso.Items.OfType<string>().ToArray();
            AbrirPopupSelector(
                "Seleccionar Guiso",
                opciones,
                cboGuiso.SelectedItem?.ToString(),
                (valor) => {
                    if (!string.IsNullOrEmpty(valor))
                        cboGuiso.SelectedItem = valor;
                }
            );
        };
    }

// Click en Cantidad (NumericUpDown)
if (nudCantidad != null)
{
    nudCantidad.Click += (s, e) => {
        using (var frmCantidad = new Form())
        {
            frmCantidad.Text = "Seleccionar Cantidad";
            frmCantidad.Size = new Size(420, 380);  // ✅ MÁS ALTO (antes 350)
            frmCantidad.StartPosition = FormStartPosition.CenterScreen;
            frmCantidad.FormBorderStyle = FormBorderStyle.FixedDialog;
            frmCantidad.MaximizeBox = false;
            frmCantidad.MinimizeBox = false;
            frmCantidad.BackColor = Color.White;
            frmCantidad.TopMost = true;
            frmCantidad.ShowInTaskbar = false;

            // ── Panel superior con el título ──
            Panel pnlTitulo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(52, 73, 94)
            };

            Label lblTitulo = new Label
            {
                Text = "🔢 SELECCIONAR CANTIDAD",
                Dock = DockStyle.Top,
    Height = 45,
    Font = new Font("Segoe UI", 13f, FontStyle.Bold),  // fuente más pequeña
    ForeColor = Color.White,
    BackColor = Color.FromArgb(52, 73, 94),
    TextAlign = ContentAlignment.MiddleCenter
            };
            pnlTitulo.Controls.Add(lblTitulo);

            // Línea divisoria
            Panel pnlDivisor = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 2,
                BackColor = Color.FromArgb(41, 128, 185)
            };
            pnlTitulo.Controls.Add(pnlDivisor);

            frmCantidad.Controls.Add(pnlTitulo);

            // ── Panel central ──
            Panel pnlCentral = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(30, 40, 30, 10)  // ✅ MÁS PADDING SUPERIOR (antes 30)
            };

            // Label de instrucción
            Label lblInstruccion = new Label
            {
                Text = "Selecciona la cantidad deseada:",
                Dock = DockStyle.Top,
                Height = 35,
                Font = new Font("Segoe UI", 12f, FontStyle.Regular),
                ForeColor = Color.FromArgb(60, 60, 60),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlCentral.Controls.Add(lblInstruccion);

            // ✅ Panel contenedor para el NumericUpDown (con mucho margen superior)
            Panel pnlNumero = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(0, 30, 0, 0)  // ✅ MÁS ESPACIO SUPERIOR (antes 15)
            };

            // NumericUpDown grande
            NumericUpDown nudCantPopup = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Minimum = 1,
                Maximum = 999,
                Value = nudCantidad.Value,
                Font = new Font("Segoe UI", 32f, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Center,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlNumero.Controls.Add(nudCantPopup);

            pnlCentral.Controls.Add(pnlNumero);
            frmCantidad.Controls.Add(pnlCentral);

            // ── Panel de botones ──
            Panel pnlBotones = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.White,
                Padding = new Padding(15, 10, 15, 10)
            };

            Button btnOk = new Button
            {
                Text = "✅ ACEPTAR",
                Dock = DockStyle.Right,
                Width = 150,
                Height = 48,
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 10, 0)
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.FlatAppearance.MouseOverBackColor = Color.FromArgb(56, 142, 60);
            btnOk.Click += (s2, e2) => {
                nudCantidad.Value = nudCantPopup.Value;
                frmCantidad.DialogResult = DialogResult.OK;
                frmCantidad.Close();
            };

Button btnCancel = new Button
            {
                Text = "❌ CANCELAR",
                Dock = DockStyle.Right,
                Width = 120,
                Height = 48,
                BackColor = Color.FromArgb(180, 180, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 10, 0)
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 200, 200);
            btnCancel.Click += (s2, e2) => {
                frmCantidad.DialogResult = DialogResult.Cancel;
                frmCantidad.Close();
            };

            pnlBotones.Controls.Add(btnOk);
            pnlBotones.Controls.Add(btnCancel);
            frmCantidad.Controls.Add(pnlBotones);

            frmCantidad.AcceptButton = btnOk;

            frmCantidad.ShowDialog();
        }
    };
}
}


// ── Método helper para abrir el PopupSelector ──
private void AbrirPopupSelector(string titulo, string[] opciones, string? seleccionActual, Action<string?> onSeleccionado)
{
    string? resultado = PopupSelector.Mostrar(titulo, opciones, seleccionActual);
    if (!string.IsNullOrEmpty(resultado))
    {
        onSeleccionado(resultado);
    }
}












private void ReiniciarSeguimientoDiario()
{
    _diaSeguimiento = DateTime.Today;
    _impresionesPorOrden.Clear();
    _primeraImpresionPorOrden.Clear();
    _ordenesAvisadas.Clear();
   
    ActualizarIndicadorImpresiones();
    RefrescarEstadoMesas();
}

// ============================================================
// INDICADOR SOBRE EL BOTÓN PRE-TICKET
// ============================================================
private void ConfigurarIndicadorImpresiones()
{
    if (btnImprimirPreTicket == null) return;

    lblIndicadorImpresiones = new Label
    {
        AutoSize = false,
        AutoEllipsis = true, 
        TextAlign = ContentAlignment.MiddleCenter,
        Font = new Font("Segoe UI", 10, FontStyle.Bold),
        Visible = true
    };
    this.Controls.Add(lblIndicadorImpresiones);   // ✅ al formulario, no al panel del botón
    lblIndicadorImpresiones.BringToFront();

    btnImprimirPreTicket.LocationChanged += (s, e) => PosicionarIndicadorImpresiones();
    btnImprimirPreTicket.SizeChanged     += (s, e) => PosicionarIndicadorImpresiones();

    PosicionarIndicadorImpresiones();
    ActualizarIndicadorImpresiones();
}

private void PosicionarIndicadorImpresiones()
{
    if (lblIndicadorImpresiones == null || btnImprimirPreTicket?.Parent == null) return;

    Point p = this.PointToClient(btnImprimirPreTicket.Parent.PointToScreen(btnImprimirPreTicket.Location));

    lblIndicadorImpresiones.Size = new Size(Math.Max(btnImprimirPreTicket.Width, 260), 28);
    lblIndicadorImpresiones.Location = new Point(p.X, p.Y - 28);
    lblIndicadorImpresiones.BringToFront();
}

private void ActualizarIndicadorImpresiones()
{
    if (lblIndicadorImpresiones == null) return;

    if (_ordenActiva == null)
    {
        lblIndicadorImpresiones.Text = "🖨 —";
        lblIndicadorImpresiones.BackColor = Color.FromArgb(70, 70, 70);
        lblIndicadorImpresiones.ForeColor = Color.LightGray;
        return;
    }

    int n = _impresionesPorOrden.TryGetValue(_ordenActiva.IdOrden, out var c) ? c : 0;

    if (n == 0)
    {
        lblIndicadorImpresiones.Text = "🖨 SIN IMPRIMIR";
        lblIndicadorImpresiones.BackColor = Color.FromArgb(70, 70, 70);
        lblIndicadorImpresiones.ForeColor = Color.LightGray;
    }
        else if (n < 3)
    {
        lblIndicadorImpresiones.Text = $"🖨 IMPRESOS: {n}";   // ✅ antes: TICKETS IMPRESOS
        lblIndicadorImpresiones.BackColor = Color.Gold;
        lblIndicadorImpresiones.ForeColor = Color.Black;
    }
    else
    {
        lblIndicadorImpresiones.Text = $"🖨 IMPRESOS: {n}";   // ✅ antes: TICKETS IMPRESOS
        lblIndicadorImpresiones.BackColor = Color.Crimson;
        lblIndicadorImpresiones.ForeColor = Color.White;
    }
}

private void RegistrarImpresion(int idOrden)
{
    _impresionesPorOrden[idOrden] = _impresionesPorOrden.GetValueOrDefault(idOrden) + 1;
    if (!_primeraImpresionPorOrden.ContainsKey(idOrden))
        _primeraImpresionPorOrden[idOrden] = DateTime.Now;

    GuardarImpresion(idOrden);
    ActualizarIndicadorImpresiones();
    RefrescarEstadoMesas();
}

private static (string Tipo, string Nombre) DescribirOrden(Orden o)
{
    string n = o.NumeroMesa ?? "";
    if (n.StartsWith("Dom", StringComparison.OrdinalIgnoreCase) || n.Equals("A Domicilio", StringComparison.OrdinalIgnoreCase))
        return ("DOMICILIO", n.Replace("Dom - ", "").Replace("A Domicilio", "Sin dirección").Trim());
    if (n.StartsWith("Llevar", StringComparison.OrdinalIgnoreCase) || n.Equals("Para Llevar", StringComparison.OrdinalIgnoreCase))
        return ("PARA LLEVAR", n.Replace("Llevar - ", "").Replace("Para Llevar", "Sin nombre").Trim());
    return ("MESA", n);
}

private void MostrarAvisoTardanza(Orden orden, int minutos)
{
    var (tipo, nombre) = DescribirOrden(orden);
    System.Media.SystemSounds.Exclamation.Play();

    var frm = new Form
    {
        Text = "⏰ ORDEN TARDADA",
        Size = new Size(620, 340),
        StartPosition = FormStartPosition.CenterScreen,
        FormBorderStyle = FormBorderStyle.FixedDialog,
        MaximizeBox = false,
        MinimizeBox = false,
        ShowInTaskbar = false,
        TopMost = true,
        BackColor = Color.Crimson
    };

    var lblTitulo = new Label
    {
        Text = "⏰ ¡ORDEN TARDANDO!",
        Dock = DockStyle.Top,
        Height = 70,
        Font = new Font("Segoe UI", 24f, FontStyle.Bold),
        ForeColor = Color.White,
        TextAlign = ContentAlignment.MiddleCenter
    };

    var lblDetalle = new Label
    {
        Text = $"{tipo}: {nombre}\n\nYa lleva {minutos} minutos\ndesde que se imprimió el ticket.\n¡Revisar en cocina!",
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", 18f, FontStyle.Bold),
        ForeColor = Color.White,
        TextAlign = ContentAlignment.MiddleCenter
    };

    var btnOk = new Button
    {
        Text = "✅ ENTENDIDO",
        Dock = DockStyle.Bottom,
        Height = 60,
        BackColor = Color.White,
        ForeColor = Color.Crimson,
        FlatStyle = FlatStyle.Flat,
        Font = new Font("Segoe UI", 16f, FontStyle.Bold),
        Cursor = Cursors.Hand
    };
    btnOk.FlatAppearance.BorderSize = 0;
    btnOk.Click += (s, e) => frm.Close();

    frm.Controls.Add(lblDetalle);
    frm.Controls.Add(lblTitulo);
    frm.Controls.Add(btnOk);
    frm.AcceptButton = btnOk;
    frm.Show(this); // no modal: no bloquea el cobro
}


private void EditarDatosOrden(int idOrden, string tipoServicio)
{
    var ordenesAbiertas = _db.ObtenerOrdenesAbiertas();
    var orden = ordenesAbiertas.FirstOrDefault(o => o.IdOrden == idOrden);
    
    if (orden == null) return;

    using (Form frmEditar = new Form())
    {
        frmEditar.Text = "Editar Datos de Orden";
        
        // ✅ AHORA TIENE MÁS ALTURA PARA INCLUIR COSTO DE ENVÍO
        int alturaBase = tipoServicio == "Para Llevar" ? 280 : 380;
        frmEditar.Size = new Size(450, alturaBase);
        frmEditar.StartPosition = FormStartPosition.CenterParent;
        frmEditar.FormBorderStyle = FormBorderStyle.FixedDialog;
        frmEditar.MaximizeBox = false;
        frmEditar.MinimizeBox = false;
        frmEditar.BackColor = Color.White;

        // ✅ CAMPO 1: Nombre/Dirección
        Label lblTipo = new Label
        {
            Text = tipoServicio == "Para Llevar" ? "Nombre del Cliente:" : "Dirección de Entrega:",
            Top = 30,
            Left = 20,
            Width = 200,
            Height = 28,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold)
        };
        frmEditar.Controls.Add(lblTipo);

        TextBox txtDatos = new TextBox
        {
            Top = 65,
            Left = 20,
            Width = 390,
            Height = 40,
            Font = new Font("Segoe UI", 13f),
            BorderStyle = BorderStyle.FixedSingle,
            Text = tipoServicio == "Para Llevar"
                ? orden.NumeroMesa.Replace("Llevar - ", "").Replace("Para Llevar", "")
                : orden.NumeroMesa.Replace("Dom - ", "").Replace("A Domicilio", "")
        };
        frmEditar.Controls.Add(txtDatos);

        // ✅ CAMPO 2: Costo de Envío (SOLO PARA DOMICILIO)
        NumericUpDown nudCostoEnvio = null!;
        
        if (tipoServicio == "A Domicilio")
        {
            Label lblCosto = new Label
            {
                Text = "Costo de Envío ($):",
                Top = 125,
                Left = 20,
                Width = 200,
                Height = 28,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold)
            };
            frmEditar.Controls.Add(lblCosto);

            // ✅ Obtener el costo actual de envío del detalle "Cargo por Envío"
            var detalleEnvio = _db.ObtenerDetallesDeOrden(idOrden)
                .FirstOrDefault(d => d.ProductoNombre.Contains("Cargo por Envío"));
            
            decimal costoActual = detalleEnvio?.PrecioUnitario ?? 30m;

            nudCostoEnvio = new NumericUpDown
            {
                Top = 160,
                Left = 20,
                Width = 150,
                Height = 40,
                Minimum = 0,
                Maximum = 500,
                Value = (decimal)costoActual,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Center,
                BorderStyle = BorderStyle.FixedSingle
            };
            frmEditar.Controls.Add(nudCostoEnvio);
        }

        // ✅ BOTÓN ACEPTAR (posición cambia según si hay costo o no)
        int topBoton = tipoServicio == "Para Llevar" ? 220 : 280;
        
        Button btnAceptar = new Button
        {
            Text = "✅ Guardar",
            Top = topBoton,
            Left = 320,
            Width = 90,
            Height = 40,
            BackColor = Color.FromArgb(46, 125, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnAceptar.FlatAppearance.BorderSize = 0;
        btnAceptar.Click += (s, ev) => {
            if (string.IsNullOrWhiteSpace(txtDatos.Text))
            {
                MessageBox.Show("Ingresa un valor válido.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ ACTUALIZAR NOMBRE/DIRECCIÓN
            string nuevoNombreOrden = tipoServicio == "Para Llevar"
                ? $"Llevar - {txtDatos.Text}"
                : $"Dom - {txtDatos.Text}";

            using var conn = new SQLiteConnection(_db._connectionString);
            conn.Open();
            string sql = "UPDATE Ordenes SET numero_mesa = @nombre WHERE id_orden = @id;";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nombre", nuevoNombreOrden);
            cmd.Parameters.AddWithValue("@id", idOrden);
            cmd.ExecuteNonQuery();

            // ✅ ACTUALIZAR COSTO DE ENVÍO (si es domicilio)
            if (tipoServicio == "A Domicilio" && nudCostoEnvio != null)
            {
                decimal nuevoCosto = nudCostoEnvio.Value;
                
                // Buscar el detalle de "Cargo por Envío"
                var detalles = _db.ObtenerDetallesDeOrden(idOrden);
                var detalleEnvio = detalles.FirstOrDefault(d => d.ProductoNombre.Contains("Cargo por Envío"));

                if (detalleEnvio != null)
                {
                    // Actualizar el existente
                    string sqlEnvio = @"UPDATE Detalle_Orden 
                                       SET precio_unitario = @precio, 
                                           subtotal = @subtotal
                                       WHERE id_detalle = @idDetalle;";
                    using var cmdEnvio = new SQLiteCommand(sqlEnvio, conn);
                    cmdEnvio.Parameters.AddWithValue("@precio", nuevoCosto);
                    cmdEnvio.Parameters.AddWithValue("@subtotal", nuevoCosto);
                    cmdEnvio.Parameters.AddWithValue("@idDetalle", detalleEnvio.IdDetalle);
                    cmdEnvio.ExecuteNonQuery();
                }
                else if (nuevoCosto > 0)
                {
                    // Crear uno nuevo si no existe y el costo es mayor a 0
                    _db.AgregarDetalle(new DetalleOrden
                    {
                        IdOrden = idOrden,
                        ProductoNombre = "Cargo por Envío",
                        Cantidad = 1,
                        PrecioUnitario = nuevoCosto,
                        Subtotal = nuevoCosto
                    });
                }
                else if (detalleEnvio != null && nuevoCosto == 0)
                {
                    // Eliminar si el costo es 0
                    _db.EliminarDetalle(detalleEnvio.IdDetalle ?? 0, idOrden);
                }
            }

            // ✅ REFRESCO AUTOMÁTICO EN LA PANTALLA PRINCIPAL
            if (_ordenActiva != null && _ordenActiva.IdOrden == idOrden)
            {
                _ordenActiva.NumeroMesa = nuevoNombreOrden;
                lblMesaActiva.Text = $"📋 {_ordenActiva.NumeroMesa}";
                _ordenActiva.Detalles = _db.ObtenerDetallesDeOrden(idOrden);
                RefrescarTicket();
                RefrescarEstadoMesas();
            }

            MessageBox.Show("✅ Datos actualizados correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            frmEditar.DialogResult = DialogResult.OK;
        };
        frmEditar.Controls.Add(btnAceptar);

        Button btnCancelar = new Button
        {
            Text = "❌ Cancelar",
            Top = topBoton,
            Left = 220,
            Width = 90,
            Height = 40,
            BackColor = Color.FromArgb(180, 180, 180),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnCancelar.FlatAppearance.BorderSize = 0;
        btnCancelar.Click += (s, ev) => { frmEditar.DialogResult = DialogResult.Cancel; };
        frmEditar.Controls.Add(btnCancelar);

        frmEditar.ShowDialog();
    }
}


    }
}
