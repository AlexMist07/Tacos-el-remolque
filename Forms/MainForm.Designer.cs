// ============================================================
// Forms/MainForm.Designer.cs — Layout Estructural Corregido
// ============================================================
namespace TacosElRemolque.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // Panel principal izquierdo, central y derecho
        private System.Windows.Forms.Panel      panelIzquierdo;
        private System.Windows.Forms.Panel      panelCentral;
        private System.Windows.Forms.Panel      panelDerecho;

        // Panel Izquierdo — Botones de mesas
        private System.Windows.Forms.Label      lblTituloMesas;
        private System.Windows.Forms.Button[]   btnMesas;          // Mesa 1-5
        private System.Windows.Forms.Button     btnParaLlevar;
        private System.Windows.Forms.Button     btnDomicilio;
        private System.Windows.Forms.Button     btnCorteDeCaja;

        // Panel Central — Captura rápida
        private System.Windows.Forms.Label      lblTituloCaptura;
        private System.Windows.Forms.Label      lblMesaActiva;
        private System.Windows.Forms.Label      lblProducto;
        private System.Windows.Forms.ComboBox   cboProducto;
        private System.Windows.Forms.Label      lblMasa;
        private System.Windows.Forms.ComboBox   cboMasa;
        private System.Windows.Forms.Label      lblOpcionMaiz;
        private System.Windows.Forms.ComboBox   cboOpcionMaiz;
        private System.Windows.Forms.Label      lblGuiso;
        private System.Windows.Forms.ComboBox   cboGuiso;
        private System.Windows.Forms.Label      lblCantidad;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.Label      lblPrecioPreview;
        private System.Windows.Forms.Button     btnAgregarProducto;

        // Panel Derecho — Ticket
        private System.Windows.Forms.Label      lblTituloTicket;
        private System.Windows.Forms.DataGridView dgvTicket;
        private System.Windows.Forms.Label      lblSubtotalLabel;
        private System.Windows.Forms.Label      lblSubtotal;
        private System.Windows.Forms.Label      lblDescuentoLabel;
        private System.Windows.Forms.Label      lblDescuento;
        private System.Windows.Forms.Label      lblTotalLabel;
        private System.Windows.Forms.Label      lblTotal;
        private System.Windows.Forms.Label      lblPromoInfo;
        private System.Windows.Forms.Button     btnEliminarLinea;
        private System.Windows.Forms.Button     btnImprimirPreTicket;
        private System.Windows.Forms.Button     btnCobrar;


// Dentro de la sección de declaraciones de controles (después de cboGuiso)
private System.Windows.Forms.ComboBox cboProductoRapido;
private System.Windows.Forms.NumericUpDown nudCantidadRapida;
private System.Windows.Forms.Button btnAgregarRapido;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ── FORM ─────────────────────────────────────────────────
            this.Text          = "🌮 Tacos \"El Remolque\" — Sistema POS";
            this.Size          = new System.Drawing.Size(1280, 780);
            this.MinimumSize   = new System.Drawing.Size(1100, 680);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor     = System.Drawing.Color.FromArgb(245, 245, 245);
            this.Font          = new System.Drawing.Font("Segoe UI", 9.5f);

            // ═══════════════════════════════════════════════════════════
            // PANEL IZQUIERDO — Botones de mesas
            // ═══════════════════════════════════════════════════════════
            panelIzquierdo = new System.Windows.Forms.Panel
            {
                Dock      = System.Windows.Forms.DockStyle.Left,
                Width     = 200,
                BackColor = System.Drawing.Color.FromArgb(30, 30, 30),
                Padding   = new System.Windows.Forms.Padding(12, 10, 12, 10)
            };

            lblTituloMesas = new System.Windows.Forms.Label
            {
                Text      = "MESAS",
                ForeColor = System.Drawing.Color.Orange,
                Font      = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold),
                Dock      = System.Windows.Forms.DockStyle.Top,
                Height    = 38,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            var flowMesas = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock          = System.Windows.Forms.DockStyle.Fill,
                FlowDirection = System.Windows.Forms.FlowDirection.TopDown,
                WrapContents  = false,
                Padding       = new System.Windows.Forms.Padding(0, 5, 0, 5)
            };

            btnMesas = new System.Windows.Forms.Button[5];
            for (int i = 0; i < 5; i++)
            {
                int mesaNum = i + 1;
                btnMesas[i] = new System.Windows.Forms.Button
                {
                    Text      = $"🪑 MESA {mesaNum}",
                    Width     = 172,
                    Height    = 65,
                    Margin    = new System.Windows.Forms.Padding(0, 0, 0, 6),
                    BackColor = System.Drawing.Color.FromArgb(0, 150, 80),
                    ForeColor = System.Drawing.Color.White,
                    FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                    Font      = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold),
                    Cursor    = System.Windows.Forms.Cursors.Hand,
                    Tag       = $"Mesa {mesaNum}"
                };
                btnMesas[i].FlatAppearance.BorderSize = 0;
                flowMesas.Controls.Add(btnMesas[i]);
            }

            var separador = new System.Windows.Forms.Label
            {
                Text      = "─────────────────",
                ForeColor = System.Drawing.Color.FromArgb(80, 80, 80),
                Width     = 172,
                Height    = 18,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font      = new System.Drawing.Font("Segoe UI", 7f),
                Margin    = new System.Windows.Forms.Padding(0, 2, 0, 2)
            };
            flowMesas.Controls.Add(separador);

            btnParaLlevar = new System.Windows.Forms.Button
            {
                Text      = "🛍 PARA LLEVAR",
                Width     = 172,
                Height    = 52,
                Margin    = new System.Windows.Forms.Padding(0, 0, 0, 6),
                BackColor = System.Drawing.Color.FromArgb(30, 110, 190),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Font      = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold),
                Cursor    = System.Windows.Forms.Cursors.Hand,
                Tag       = "Para Llevar"
            };
            btnParaLlevar.FlatAppearance.BorderSize = 0;
            flowMesas.Controls.Add(btnParaLlevar);

            btnDomicilio = new System.Windows.Forms.Button
            {
                Text      = "🛵 A DOMICILIO",
                Width     = 172,
                Height    = 52,
                Margin    = new System.Windows.Forms.Padding(0, 0, 0, 6),
                BackColor = System.Drawing.Color.FromArgb(140, 60, 180),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Font      = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold),
                Cursor    = System.Windows.Forms.Cursors.Hand,
                Tag       = "A Domicilio"
            };
            btnDomicilio.FlatAppearance.BorderSize = 0;
            flowMesas.Controls.Add(btnDomicilio);

            var panelCorte = new System.Windows.Forms.Panel
            {
                Dock      = System.Windows.Forms.DockStyle.Bottom,
                Height    = 52,
                BackColor = System.Drawing.Color.FromArgb(30, 30, 30)
            };

            btnCorteDeCaja = new System.Windows.Forms.Button
            {
                Text      = "📊 Corte de Caja",
                Dock      = System.Windows.Forms.DockStyle.Fill,
                BackColor = System.Drawing.Color.FromArgb(60, 60, 60),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold),
                Cursor    = System.Windows.Forms.Cursors.Hand
            };
            btnCorteDeCaja.FlatAppearance.BorderSize = 0;
            panelCorte.Controls.Add(btnCorteDeCaja);

            panelIzquierdo.Controls.Add(flowMesas);
            panelIzquierdo.Controls.Add(panelCorte);
            panelIzquierdo.Controls.Add(lblTituloMesas);

// ═══════════════════════════════════════════════════════════
// PANEL CENTRAL — Captura rápida (REDISEÑADO PARA TOUCH)
// ═══════════════════════════════════════════════════════════
panelCentral = new System.Windows.Forms.Panel
{
    Dock = System.Windows.Forms.DockStyle.Left,
    Width = 520,  // ✅ UN POCO MÁS ANCHO
    BackColor = System.Drawing.Color.White,
    Padding = new System.Windows.Forms.Padding(12, 6, 12, 6)
};

// ── TableLayoutPanel principal ──
// DESPUÉS — 10 filas, precio y botón al final:
TableLayoutPanel tlpPrincipal = new TableLayoutPanel
{
    Dock = DockStyle.Fill,
    ColumnCount = 1,
    RowCount = 10,
    BackColor = Color.White,
    Padding = new Padding(0)
};

tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));   // 0 Título
tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));   // 1 MesaActiva
tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // 2 Captura (ocupa lo disponible)
tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));   // 3 gbPlato  ← dinámico
tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));   // 4 btnExcel ← dinámico
tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 115));  // 5 gbComentario ← dinámico
tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));  // 6 gbNota ← dinámico
tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));   // 7 Precio
tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));   // 8 Botón Agregar
tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 0));    // 9 Espacio (ya no necesario)

// ── Título ──
this.lblTituloCaptura = new Label
{
    Text = "📋 CAPTURA RÁPIDA",
    Font = new Font("Segoe UI", 13f, FontStyle.Bold),
    ForeColor = Color.FromArgb(180, 50, 0),
    Dock = DockStyle.Fill,
    TextAlign = ContentAlignment.MiddleLeft,
    BackColor = Color.White
};
tlpPrincipal.Controls.Add(this.lblTituloCaptura, 0, 0);

// ── Mesa activa ──
this.lblMesaActiva = new Label
{
    Text = "🔹 Selecciona una mesa del panel izquierdo",
    ForeColor = Color.FromArgb(100, 100, 100),
    Dock = DockStyle.Fill,
    Font = new Font("Segoe UI", 9f, FontStyle.Italic),
    TextAlign = ContentAlignment.MiddleLeft,
    BackColor = Color.White
};
tlpPrincipal.Controls.Add(this.lblMesaActiva, 0, 1);

// ── Layout de captura ──
TableLayoutPanel layoutCaptura = new TableLayoutPanel
{
    Dock = DockStyle.Fill,
    ColumnCount = 2,
    RowCount = 5,
    BackColor = Color.White,
    Padding = new Padding(0, 8, 0, 8)  // ✅ MÁS PADDING
};

layoutCaptura.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));  // ✅ MÁS ANCHO
layoutCaptura.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

// ✅ FILAS MÁS GRANDES PARA TOUCH
layoutCaptura.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));  // 0 Producto
layoutCaptura.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));  // 1 Masa
layoutCaptura.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));  // 2 Opción Maíz
layoutCaptura.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));  // 3 Guiso
layoutCaptura.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));  // 4 Cantidad


// FUNCIÓN PARA AGREGAR FILAS
void AgregarFila(Control lbl, Control ctrl, int fila)
{
    lbl.Anchor = AnchorStyles.Left | AnchorStyles.Right;
    ctrl.Anchor = AnchorStyles.Left | AnchorStyles.Right;
    lbl.Margin = new Padding(0, 2, 8, 2);
    ctrl.Margin = new Padding(0, 2, 0, 2);
    layoutCaptura.Controls.Add(lbl, 0, fila);
    layoutCaptura.Controls.Add(ctrl, 1, fila);
}

// ✅ CREAR CONTROLES MÁS GRANDES
this.lblProducto = CrearLabelTouch("Producto:");
this.cboProducto = CrearComboTouch();
this.lblMasa = CrearLabelTouch("Tipo Masa:");
this.cboMasa = CrearComboTouch();
this.lblOpcionMaiz = CrearLabelTouch("Opción Maíz:");
this.cboOpcionMaiz = CrearComboTouch();
this.lblGuiso = CrearLabelTouch("Guiso:");
this.cboGuiso = CrearComboTouch();
this.lblCantidad = CrearLabelTouch("Cantidad:");
this.nudCantidad = new NumericUpDown
{
    Minimum = 1,
    Maximum = 99,
    Value = 1,
    Font = new Font("Segoe UI", 15f, FontStyle.Bold),
    Width = 100,
    Height = 38,
    BackColor = Color.White,
    BorderStyle = BorderStyle.FixedSingle,
    TextAlign = HorizontalAlignment.Center
};

AgregarFila(this.lblProducto, this.cboProducto, 0);
AgregarFila(this.lblMasa, this.cboMasa, 1);
AgregarFila(this.lblOpcionMaiz, this.cboOpcionMaiz, 2);
AgregarFila(this.lblGuiso, this.cboGuiso, 3);
AgregarFila(this.lblCantidad, this.nudCantidad, 4);

tlpPrincipal.Controls.Add(layoutCaptura, 0, 2);

// ── Preview de precio ──
this.lblPrecioPreview = new Label
{
    Text = "$0.00",
    Font = new Font("Segoe UI", 17f, FontStyle.Bold),
    ForeColor = Color.FromArgb(46, 125, 50),
    Dock = DockStyle.Fill,
    TextAlign = ContentAlignment.MiddleRight,
    BackColor = Color.White
};
tlpPrincipal.Controls.Add(this.lblPrecioPreview, 0, 7);

// ── Botón Agregar ──
this.btnAgregarProducto = new Button
{
    Text = "➕ AGREGAR A LA ORDEN",
    Dock = DockStyle.Fill,
    BackColor = Color.FromArgb(230, 81, 0),
    ForeColor = Color.White,
    FlatStyle = FlatStyle.Flat,
    Font = new Font("Segoe UI", 13f, FontStyle.Bold),
    Cursor = Cursors.Hand
};
this.btnAgregarProducto.FlatAppearance.BorderSize = 0;
this.btnAgregarProducto.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 100, 20);
this.btnAgregarProducto.FlatAppearance.MouseDownBackColor = Color.FromArgb(191, 54, 12);
tlpPrincipal.Controls.Add(this.btnAgregarProducto, 0, 8);

// ── Espacio libre ──


this._tlpCaptura = tlpPrincipal;   // ← agrega esta línea
panelCentral.Controls.Add(tlpPrincipal);



            // ═══════════════════════════════════════════════════════════
            // PANEL DERECHO — Ticket en tiempo real
            // ═══════════════════════════════════════════════════════════
            panelDerecho = new System.Windows.Forms.Panel
            {
                Dock      = System.Windows.Forms.DockStyle.Fill,
                BackColor = System.Drawing.Color.White,
                Padding   = new System.Windows.Forms.Padding(16)
            };

            lblTituloTicket = new System.Windows.Forms.Label
            {
                Text      = "DETALLE DE ORDEN",
                Font      = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(30, 30, 30),
                Dock      = System.Windows.Forms.DockStyle.Top,
                Height    = 40,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            };

            dgvTicket = new System.Windows.Forms.DataGridView
            {
                Dock                = System.Windows.Forms.DockStyle.Fill,
                ReadOnly            = true,
                AllowUserToAddRows  = false,
                SelectionMode       = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor     = System.Drawing.Color.White,
                BorderStyle         = System.Windows.Forms.BorderStyle.None,
                RowHeadersVisible   = false,
                Font                = new System.Drawing.Font("Segoe UI", 9.5f),
                AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            };

            var panelTotales = new System.Windows.Forms.Panel
            {
                Dock      = System.Windows.Forms.DockStyle.Bottom,
                Height    = 160,
                BackColor = System.Drawing.Color.FromArgb(248, 248, 248)
            };

            lblPromoInfo = new System.Windows.Forms.Label
            {
                Text      = "",
                ForeColor = System.Drawing.Color.FromArgb(0, 130, 60),
                Font      = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Italic),
                Dock      = System.Windows.Forms.DockStyle.Top,
                Height    = 40,
                TextAlign = System.Drawing.ContentAlignment.TopLeft
            };

            var layoutTotales = new System.Windows.Forms.TableLayoutPanel
            {
                Dock        = System.Windows.Forms.DockStyle.Fill,
                ColumnCount = 2,
                RowCount    = 3
            };
            layoutTotales.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55));
            layoutTotales.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45));

            lblSubtotalLabel  = CrearLabelTotales("Subtotal:");
            lblSubtotal       = CrearLabelTotalesValor("$0.00");
            lblDescuentoLabel = CrearLabelTotales("Descuento promo:");
            lblDescuentoLabel.ForeColor = System.Drawing.Color.FromArgb(0, 130, 60);
            lblDescuento      = CrearLabelTotalesValor("-$0.00");
            lblDescuento.ForeColor = System.Drawing.Color.FromArgb(0, 130, 60);
            lblTotalLabel     = CrearLabelTotales("TOTAL A COBRAR:");
            lblTotalLabel.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
            lblTotal          = CrearLabelTotalesValor("$0.00");
            lblTotal.Font     = new System.Drawing.Font("Segoe UI", 16f, System.Drawing.FontStyle.Bold);
            lblTotal.ForeColor = System.Drawing.Color.FromArgb(180, 50, 0);

            layoutTotales.Controls.Add(lblSubtotalLabel,  0, 0);
            layoutTotales.Controls.Add(lblSubtotal,       1, 0);
            layoutTotales.Controls.Add(lblDescuentoLabel, 0, 1);
            layoutTotales.Controls.Add(lblDescuento,      1, 1);
            layoutTotales.Controls.Add(lblTotalLabel,     0, 2);
            layoutTotales.Controls.Add(lblTotal,          1, 2);

            panelTotales.Controls.Add(layoutTotales);
            panelTotales.Controls.Add(lblPromoInfo);

            var panelAcciones = new System.Windows.Forms.Panel
            {
                Dock   = System.Windows.Forms.DockStyle.Bottom,
                Height = 60
            };

            btnEliminarLinea = new System.Windows.Forms.Button
            {
                Text      = "🗑 Quitar línea",
                Dock      = System.Windows.Forms.DockStyle.Left,
                Width     = 150,
                BackColor = System.Drawing.Color.FromArgb(100, 100, 100),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Cursor    = System.Windows.Forms.Cursors.Hand
            };

            btnImprimirPreTicket = new System.Windows.Forms.Button
            {
                Text      = "🖨 Pre-Ticket",
                Dock      = System.Windows.Forms.DockStyle.Left,
                Width     = 150,
                BackColor = System.Drawing.Color.FromArgb(50, 100, 180),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Cursor    = System.Windows.Forms.Cursors.Hand
            };

            btnCobrar = new System.Windows.Forms.Button
            {
                Text      = "✅ COBRAR Y CERRAR",
                Dock      = System.Windows.Forms.DockStyle.Fill,
                BackColor = System.Drawing.Color.FromArgb(0, 150, 80),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Font      = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold),
                Cursor    = System.Windows.Forms.Cursors.Hand
            };

            panelAcciones.Controls.Add(btnCobrar);
            panelAcciones.Controls.Add(btnImprimirPreTicket);
            panelAcciones.Controls.Add(btnEliminarLinea);

            panelDerecho.Controls.Add(dgvTicket);
            panelDerecho.Controls.Add(panelTotales);
            panelDerecho.Controls.Add(panelAcciones);
            panelDerecho.Controls.Add(lblTituloTicket);

            // ═══════════════════════════════════════════════════════════
            // ── AGREGAR PANELES AL FORM (ORDEN ESTRUCTURAL INVERSO) ──
            // ═══════════════════════════════════════════════════════════
            this.Controls.Clear();
            
            // 1. Añadir primero el panel que ocupa el espacio libre restante (DockStyle.Fill)
            this.Controls.Add(panelDerecho);   
            
            // 2. Añadir el panel intermedio acoplado a la izquierda
            this.Controls.Add(panelCentral);   
            
            // 3. Añadir al final el panel que debe ir pegado al extremo izquierdo de la ventana
            this.Controls.Add(panelIzquierdo); 

            this.ResumeLayout(false);
            this.PerformLayout();
        }

           // ── Helpers Estáticos ─────────────────────────────────────────
        private static System.Windows.Forms.Label CrearLabel(string texto) =>
            new() { Text = texto,
                    TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                    ForeColor = System.Drawing.Color.FromArgb(60, 60, 60) };

        private static System.Windows.Forms.ComboBox CrearCombo() =>
            new() { DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
                    Font = new System.Drawing.Font("Segoe UI", 10f) };

        private static System.Windows.Forms.Label CrearLabelTotales(string texto) =>
            new() { Text = texto, Dock = System.Windows.Forms.DockStyle.Fill,
                    TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                    Font = new System.Drawing.Font("Segoe UI", 10f) };

        private static System.Windows.Forms.Label CrearLabelTotalesValor(string texto) =>
            new() { Text = texto, Dock = System.Windows.Forms.DockStyle.Fill,
                    TextAlign = System.Drawing.ContentAlignment.MiddleRight,
                    Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold) };

        // ── Helpers Estáticos para TOUCH ──
private static System.Windows.Forms.Label CrearLabelTouch(string texto) =>
    new()
    {
        Text = texto,
        TextAlign = System.Drawing.ContentAlignment.MiddleRight,
        ForeColor = System.Drawing.Color.FromArgb(60, 60, 60),
        Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold),  // ✅ 14f
        Height = 40,  // ✅ MÁS ALTO
        AutoSize = false
    };

private static System.Windows.Forms.ComboBox CrearComboTouch() =>
    new()
    {
        DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
        Font = new System.Drawing.Font("Segoe UI", 15f),  // ✅ 15f
        Height = 46,  // ✅ MÁS ALTO
        BackColor = System.Drawing.Color.White,
        FlatStyle = System.Windows.Forms.FlatStyle.Flat,
        IntegralHeight = false,
        DropDownHeight = 300
    };
    }

    
}
