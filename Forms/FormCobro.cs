// ============================================================
// Forms/FormCobro.cs — Reemplaza TODO el archivo existente
// ============================================================
using System;
using System.Drawing;
using System.Windows.Forms;

namespace TacosElRemolque.Forms
{
    public class FormCobro : Form
    {
        // ── Propiedades públicas ──────────────────────────────────────
        public string  MetodoPago        { get; private set; } = "Efectivo";
        public bool    EsPagoDividido    { get; private set; } = false;
        public decimal MontoEfectivo     { get; private set; } = 0m;
        public decimal MontoTarjeta      { get; private set; } = 0m;
        public decimal MontoTransferencia{ get; private set; } = 0m;

        // ── Campos privados ───────────────────────────────────────────
        private readonly decimal _totalACobrar;
        private string _metodoSimple = "Efectivo";

        // Controles que necesitamos tocar desde varios métodos
        private Label          lblCambioLabel      = null!;
        private Label          lblCambioValor      = null!;
        private Panel          pnlPagoSimple       = null!;
        private Panel          pnlPagoDividido     = null!;
        private NumericUpDown  nudPagoCon          = null!;
        private Label          lblPagoConLabel     = null!;
        private NumericUpDown  nudEfectivoDiv      = null!;
        private NumericUpDown  nudTarjetaDiv       = null!;
        private NumericUpDown  nudTransferenciaDiv = null!;
        private Label          lblSumaDividida     = null!;
        private Label          lblDiferenciaDiv    = null!;
        private Button         btnEfectivo         = null!;
        private Button         btnTarjeta          = null!;
        private Button         btnTransferencia    = null!;
        private Button         btnDividido         = null!;

public decimal MontoRecibido    { get; private set; } = 0m;
public decimal CambioCalculado  { get; private set; } = 0m;
public decimal MontoEfectivoEntregado { get; private set; } = 0m; // ✅ NUEVO: lo que la persona entregó físicamente

        // ── Constructor ───────────────────────────────────────────────
        public FormCobro(decimal totalACobrar)
        {
            _totalACobrar = totalACobrar;
            BuildUI();
        }

        // ─────────────────────────────────────────────────────────────
        // CONSTRUCCIÓN DE LA INTERFAZ
        // ─────────────────────────────────────────────────────────────
        private void BuildUI()
        {
            this.Text            = "💳 Cobrar Orden";
            this.Size            = new Size(520, 600);
            this.MinimumSize     = new Size(480, 560);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.BackColor       = Color.White;
            this.Font            = new Font("Segoe UI", 10f);

            // ── Layout raíz: 5 filas ──────────────────────────────────
            var root = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 1,
                RowCount    = 5,
                BackColor   = Color.White,
                Padding     = new Padding(0)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));   // 0 Total
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));   // 1 Botones método
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // 2 Panel activo
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));   // 3 Cambio
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));   // 4 Confirmar

            // ── Fila 0: Total a cobrar ────────────────────────────────
            var pnlEncabezado = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 30, 30) };
            var lblTituloTotal = new Label
            {
                Text      = "TOTAL A COBRAR",
                ForeColor = Color.FromArgb(180, 180, 180),
                Font      = new Font("Segoe UI", 9f),
                Dock      = DockStyle.Top,
                Height    = 22,
                TextAlign = ContentAlignment.BottomCenter
            };
            var lblTotalGrande = new Label
            {
                Text      = $"${_totalACobrar:F2}",
                ForeColor = Color.FromArgb(255, 160, 40),
                Font      = new Font("Segoe UI", 26f, FontStyle.Bold),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.TopCenter
            };
            pnlEncabezado.Controls.Add(lblTotalGrande);
            pnlEncabezado.Controls.Add(lblTituloTotal);
            root.Controls.Add(pnlEncabezado, 0, 0);

            // ── Fila 1: Botones de método ─────────────────────────────
            var pnlMetodos = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 245, 245),
                Padding   = new Padding(10, 10, 10, 6)
            };
            var flowMetodos = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent
            };

            btnEfectivo      = CrearBtnMetodo("💵 Efectivo",  Color.FromArgb(46, 125, 50));
            btnTarjeta       = CrearBtnMetodo("💳 Tarjeta",   Color.FromArgb(21, 101, 192));
            btnTransferencia = CrearBtnMetodo("📱 Transfer.", Color.FromArgb(100, 60, 180));
            btnDividido      = CrearBtnMetodo("⚡ Dividido",  Color.FromArgb(180, 90, 0));

            btnEfectivo.Click      += (s, e) => SeleccionarMetodoSimple("Efectivo",       btnEfectivo);
            btnTarjeta.Click       += (s, e) => SeleccionarMetodoSimple("Tarjeta",        btnTarjeta);
            btnTransferencia.Click += (s, e) => SeleccionarMetodoSimple("Transferencia",  btnTransferencia);
            btnDividido.Click      += (s, e) => SeleccionarModoDividido();

            flowMetodos.Controls.AddRange(new Control[] { btnEfectivo, btnTarjeta, btnTransferencia, btnDividido });
            pnlMetodos.Controls.Add(flowMetodos);
            root.Controls.Add(pnlMetodos, 0, 1);

            // ── Fila 2: Paneles de captura (apilados) ─────────────────
            pnlPagoSimple   = BuildPanelPagoSimple();
            pnlPagoDividido = BuildPanelPagoDividido();

            pnlPagoSimple.Dock   = DockStyle.Fill;
            pnlPagoDividido.Dock = DockStyle.Fill;
            pnlPagoDividido.Visible = false;

            var pnlContenedor = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            pnlContenedor.Controls.Add(pnlPagoDividido);
            pnlContenedor.Controls.Add(pnlPagoSimple);
            root.Controls.Add(pnlContenedor, 0, 2);

            // ── Fila 3: Cambio / diferencia ───────────────────────────
            var pnlCambio = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 255, 240),
                Padding   = new Padding(16, 8, 16, 8)
            };
            lblCambioLabel = new Label
            {
                Text      = "Cambio a entregar:",
                Dock      = DockStyle.Left,
                Width     = 200,
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 100, 40),
                TextAlign = ContentAlignment.MiddleLeft
            };
            lblCambioValor = new Label
            {
                Text      = "$0.00",
                Dock      = DockStyle.Fill,
                Font      = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 140, 60),
                TextAlign = ContentAlignment.MiddleRight
            };
            pnlCambio.Controls.Add(lblCambioValor);
            pnlCambio.Controls.Add(lblCambioLabel);
            root.Controls.Add(pnlCambio, 0, 3);

            // ── Fila 4: Confirmar / Cancelar ──────────────────────────
            var pnlAcciones = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Color.White,
                Padding   = new Padding(12, 10, 12, 10)
            };
            var btnConfirmar = new Button
            {
                Text      = "✅ CONFIRMAR COBRO",
                Dock      = DockStyle.Fill,
                BackColor = Color.FromArgb(0, 150, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 170, 90);
            btnConfirmar.Click += BtnConfirmar_Click;

            var btnCancelar = new Button
            {
                Text      = "❌",
                Dock      = DockStyle.Right,
                Width     = 52,
                BackColor = Color.FromArgb(200, 200, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; };

            pnlAcciones.Controls.Add(btnConfirmar);
            pnlAcciones.Controls.Add(btnCancelar);
            root.Controls.Add(pnlAcciones, 0, 4);

            this.Controls.Add(root);
            this.AcceptButton = btnConfirmar;

            // Estado inicial: Efectivo seleccionado
            SeleccionarMetodoSimple("Efectivo", btnEfectivo);
        }

        // ─────────────────────────────────────────────────────────────
        // PANEL PAGO SIMPLE
        // ─────────────────────────────────────────────────────────────
        private Panel BuildPanelPagoSimple()
        {
            var pnl = new Panel { BackColor = Color.White, Padding = new Padding(20, 16, 20, 8) };

            lblPagoConLabel = new Label
            {
                Text      = "¿Con cuánto paga el cliente?",
                Dock      = DockStyle.Top,
                Height    = 30,
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 60, 60),
                TextAlign = ContentAlignment.MiddleLeft
            };

            nudPagoCon = new NumericUpDown
            {
                Dock          = DockStyle.Top,
                Height        = 58,
                Minimum       = 0,
                Maximum       = 99999,
                DecimalPlaces = 2,
                Increment     = 10,
                Value         = Math.Ceiling(_totalACobrar / 10) * 10,
                Font          = new Font("Segoe UI", 26f, FontStyle.Bold),
                TextAlign     = HorizontalAlignment.Center,
                BackColor     = Color.White,
                BorderStyle   = BorderStyle.FixedSingle
            };
            nudPagoCon.ValueChanged += (s, e) => ActualizarCambioSimple();

            // Atajos de billetes
            var pnlAtaljos = new FlowLayoutPanel
            {
                Dock          = DockStyle.Top,
                Height        = 52,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.White,
                Padding       = new Padding(0, 8, 0, 0)
            };

            foreach (decimal b in new decimal[] { 20, 50, 100, 200, 500 })
            {
                decimal billete = b;
                var btn = new Button
                {
                    Text      = $"${b:0}",
                    Width     = 65,
                    Height    = 40,
                    Margin    = new Padding(0, 0, 6, 0),
                    BackColor = Color.FromArgb(240, 240, 240),
                    FlatStyle = FlatStyle.Flat,
                    Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                    Cursor    = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize  = 1;
                btn.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
                btn.Click += (s, e) =>
                {
                    // Acumula billetes hasta cubrir el total
                    decimal acum = 0;
                    while (acum < _totalACobrar) acum += billete;
                    nudPagoCon.Value = acum;
                };
                pnlAtaljos.Controls.Add(btn);
            }

            var btnExacto = new Button
            {
                Text      = "Exacto",
                Width     = 65,
                Height    = 40,
                BackColor = Color.FromArgb(200, 230, 255),
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnExacto.FlatAppearance.BorderSize = 0;
            btnExacto.Click += (s, e) => { nudPagoCon.Value = _totalACobrar; };
            pnlAtaljos.Controls.Add(btnExacto);

            var lblNota = new Label
            {
                Text      = "ⓘ El cambio solo se calcula en modo Efectivo",
                Dock      = DockStyle.Bottom,
                Height    = 22,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnl.Controls.Add(lblNota);
            pnl.Controls.Add(pnlAtaljos);
            pnl.Controls.Add(nudPagoCon);
            pnl.Controls.Add(lblPagoConLabel);
            return pnl;
        }

        // ─────────────────────────────────────────────────────────────
        // PANEL PAGO DIVIDIDO
        // ─────────────────────────────────────────────────────────────
        private Panel BuildPanelPagoDividido()
        {
            var pnl = new Panel { BackColor = Color.White, Padding = new Padding(20, 12, 20, 8) };

            var lblInstruccion = new Label
            {
                Text      = "Distribuye el total entre los métodos:",
                Dock      = DockStyle.Top,
                Height    = 28,
                Font      = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 60, 60),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Tabla 3×3: [label | nud | botón Resto]
            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Top,
                Height      = 165,
                ColumnCount = 3,
                RowCount    = 3,
                BackColor   = Color.White
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));

            nudEfectivoDiv      = CrearNudDividido();
            nudTarjetaDiv       = CrearNudDividido();
            nudTransferenciaDiv = CrearNudDividido();

            nudEfectivoDiv.ValueChanged      += (s, e) => ActualizarResumenDividido();
            nudTarjetaDiv.ValueChanged       += (s, e) => ActualizarResumenDividido();
            nudTransferenciaDiv.ValueChanged += (s, e) => ActualizarResumenDividido();

            // Fila 0: Efectivo
            tbl.Controls.Add(CrearLabelDiv("💵 Efectivo:"), 0, 0);
            tbl.Controls.Add(nudEfectivoDiv, 1, 0);
            tbl.Controls.Add(CrearBtnResto(nudEfectivoDiv,
                () => _totalACobrar - nudTarjetaDiv.Value - nudTransferenciaDiv.Value), 2, 0);

            // Fila 1: Tarjeta
            tbl.Controls.Add(CrearLabelDiv("💳 Tarjeta:"), 0, 1);
            tbl.Controls.Add(nudTarjetaDiv, 1, 1);
            tbl.Controls.Add(CrearBtnResto(nudTarjetaDiv,
                () => _totalACobrar - nudEfectivoDiv.Value - nudTransferenciaDiv.Value), 2, 1);

            // Fila 2: Transferencia
            tbl.Controls.Add(CrearLabelDiv("📱 Transfer.:"), 0, 2);
            tbl.Controls.Add(nudTransferenciaDiv, 1, 2);
            tbl.Controls.Add(CrearBtnResto(nudTransferenciaDiv,
                () => _totalACobrar - nudEfectivoDiv.Value - nudTarjetaDiv.Value), 2, 2);

            lblSumaDividida = new Label
            {
                Dock      = DockStyle.Top,
                Height    = 28,
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.FromArgb(40, 40, 40)
            };
            lblDiferenciaDiv = new Label
            {
                Dock      = DockStyle.Top,
                Height    = 24,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Italic),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.Gray
            };

            pnl.Controls.Add(lblDiferenciaDiv);
            pnl.Controls.Add(lblSumaDividida);
            pnl.Controls.Add(tbl);
            pnl.Controls.Add(lblInstruccion);
            return pnl;
        }

        // ─────────────────────────────────────────────────────────────
        // HELPERS DE CONTROLES
        // ─────────────────────────────────────────────────────────────
        private static Button CrearBtnMetodo(string texto, Color colorActivo)
        {
            var btn = new Button
            {
                Text      = texto,
                Width     = 110,
                Height    = 44,
                Margin    = new Padding(0, 0, 6, 0),
                BackColor = Color.FromArgb(220, 220, 220),
                ForeColor = Color.FromArgb(60, 60, 60),
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor    = Cursors.Hand,
                Tag       = colorActivo           // guardamos el color para resaltarlo
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static NumericUpDown CrearNudDividido() => new()
        {
            Dock          = DockStyle.Fill,
            Minimum       = 0,
            Maximum       = 99999,
            DecimalPlaces = 2,
            Increment     = 10,
            Value         = 0,
            Font          = new Font("Segoe UI", 14f, FontStyle.Bold),
            TextAlign     = HorizontalAlignment.Center,
            BackColor     = Color.White,
            BorderStyle   = BorderStyle.FixedSingle,
            Margin        = new Padding(4, 6, 4, 6)
        };

        private static Label CrearLabelDiv(string texto) => new()
        {
            Text      = texto,
            Dock      = DockStyle.Fill,
            Font      = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(60, 60, 60),
            TextAlign = ContentAlignment.MiddleRight,
            Padding   = new Padding(0, 0, 8, 0)
        };

        private Button CrearBtnResto(NumericUpDown nudDestino, Func<decimal> calcResto)
        {
            var btn = new Button
            {
                Text      = "Resto",
                Dock      = DockStyle.Fill,
                Margin    = new Padding(4, 8, 0, 8),
                BackColor = Color.FromArgb(235, 245, 255),
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize  = 1;
            btn.FlatAppearance.BorderColor = Color.FromArgb(180, 210, 240);
            btn.Click += (s, e) =>
            {
                decimal resto = calcResto();
                nudDestino.Value = resto > 0 ? Math.Min(resto, nudDestino.Maximum) : 0;
            };
            return btn;
        }

        // ─────────────────────────────────────────────────────────────
        // LÓGICA DE SELECCIÓN
        // ─────────────────────────────────────────────────────────────
        private void SeleccionarMetodoSimple(string metodo, Button btnActivo)
        {
            EsPagoDividido = false;
            _metodoSimple  = metodo;

            // Resetear colores de todos los botones
            foreach (var btn in new[] { btnEfectivo, btnTarjeta, btnTransferencia, btnDividido })
            {
                btn.BackColor = Color.FromArgb(220, 220, 220);
                btn.ForeColor = Color.FromArgb(60, 60, 60);
            }
            // Resaltar el activo
            if (btnActivo.Tag is Color c)
            {
                btnActivo.BackColor = c;
                btnActivo.ForeColor = Color.White;
            }

            pnlPagoSimple.Visible   = true;
            pnlPagoDividido.Visible = false;

            bool esEfectivo = metodo == "Efectivo";
            nudPagoCon.Enabled        = esEfectivo;
            lblPagoConLabel.ForeColor = esEfectivo
                ? Color.FromArgb(60, 60, 60)
                : Color.FromArgb(180, 180, 180);

            ActualizarCambioSimple();
        }

        private void SeleccionarModoDividido()
        {
            EsPagoDividido = true;

            foreach (var btn in new[] { btnEfectivo, btnTarjeta, btnTransferencia, btnDividido })
            {
                btn.BackColor = Color.FromArgb(220, 220, 220);
                btn.ForeColor = Color.FromArgb(60, 60, 60);
            }
            btnDividido.BackColor = Color.FromArgb(180, 90, 0);
            btnDividido.ForeColor = Color.White;

            pnlPagoSimple.Visible   = false;
            pnlPagoDividido.Visible = true;

            // Valor inicial: todo en efectivo
            nudEfectivoDiv.Value      = _totalACobrar;
            nudTarjetaDiv.Value       = 0;
            nudTransferenciaDiv.Value = 0;

            ActualizarResumenDividido();
        }

        // ─────────────────────────────────────────────────────────────
        // CÁLCULOS EN TIEMPO REAL
        // ─────────────────────────────────────────────────────────────
        private void ActualizarCambioSimple()
        {
            if (_metodoSimple != "Efectivo")
            {
                lblCambioLabel.Text      = "Método de pago:";
                lblCambioValor.Text      = _metodoSimple;
                lblCambioValor.ForeColor = Color.FromArgb(21, 101, 192);
                return;
            }

            decimal cambio = nudPagoCon.Value - _totalACobrar;
            lblCambioLabel.Text = "Cambio a entregar:";

            if (cambio >= 0)
            {
                lblCambioValor.ForeColor = Color.FromArgb(0, 140, 60);
                lblCambioValor.Text      = $"${cambio:F2}";
            }
            else
            {
                lblCambioValor.ForeColor = Color.FromArgb(180, 30, 30);
                lblCambioValor.Text      = $"Falta ${(-cambio):F2}";
            }
        }

        private void ActualizarResumenDividido()
        {
            decimal suma       = nudEfectivoDiv.Value + nudTarjetaDiv.Value + nudTransferenciaDiv.Value;
            decimal diferencia = suma - _totalACobrar;

            lblSumaDividida.Text = $"Suma: ${suma:F2}   /   Total: ${_totalACobrar:F2}";

            if (Math.Abs(diferencia) < 0.01m)
            {
                lblDiferenciaDiv.Text      = "✅ Montos cuadran exactamente";
                lblDiferenciaDiv.ForeColor = Color.FromArgb(0, 130, 60);
                lblCambioLabel.Text        = "Estado:";
                lblCambioValor.Text        = "✅ Listo";
                lblCambioValor.ForeColor   = Color.FromArgb(0, 130, 60);
            }
            else if (diferencia > 0)
            {
                // El cliente paga más de lo necesario (habrá cambio en efectivo)
                decimal cambioEfec = nudEfectivoDiv.Value
                    - Math.Max(0, _totalACobrar - nudTarjetaDiv.Value - nudTransferenciaDiv.Value);

                lblDiferenciaDiv.Text      = $"Sobran ${diferencia:F2} — cambio en efectivo";
                lblDiferenciaDiv.ForeColor = Color.FromArgb(0, 100, 200);
                lblCambioLabel.Text        = "Cambio efectivo:";
                lblCambioValor.Text        = $"${cambioEfec:F2}";
                lblCambioValor.ForeColor   = Color.FromArgb(0, 140, 60);
            }
            else
            {
                lblDiferenciaDiv.Text      = $"⚠️ Faltan ${(-diferencia):F2} por asignar";
                lblDiferenciaDiv.ForeColor = Color.FromArgb(180, 30, 30);
                lblCambioLabel.Text        = "Diferencia:";
                lblCambioValor.Text        = $"-${(-diferencia):F2}";
                lblCambioValor.ForeColor   = Color.FromArgb(180, 30, 30);
            }
        }

        // ─────────────────────────────────────────────────────────────
        // CONFIRMAR COBRO
        // ─────────────────────────────────────────────────────────────
       private void BtnConfirmar_Click(object? sender, EventArgs e)
{
    if (EsPagoDividido)
    {
        decimal suma = nudEfectivoDiv.Value + nudTarjetaDiv.Value + nudTransferenciaDiv.Value;

        if (suma < _totalACobrar - 0.01m)
        {
            MessageBox.Show(
                $"⚠️ Los montos ingresados (${suma:F2}) no cubren el total (${_totalACobrar:F2}).\n\n" +
                $"Falta asignar ${(_totalACobrar - suma):F2}.",
                "Pago incompleto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        decimal netoNecesarioEfectivo = Math.Max(0, _totalACobrar - nudTarjetaDiv.Value - nudTransferenciaDiv.Value);
        MontoEfectivo      = Math.Min(nudEfectivoDiv.Value, netoNecesarioEfectivo);
        MontoTarjeta       = nudTarjetaDiv.Value;
        MontoTransferencia = nudTransferenciaDiv.Value;

        MontoRecibido   = suma;
        CambioCalculado = Math.Max(0, nudEfectivoDiv.Value - MontoEfectivo);
 MontoEfectivoEntregado = nudEfectivoDiv.Value; // ✅ NUEVO


        var partes = new System.Collections.Generic.List<string>();
        if (MontoEfectivo      > 0) partes.Add($"Efectivo ${MontoEfectivo:F2}");
        if (MontoTarjeta       > 0) partes.Add($"Tarjeta ${MontoTarjeta:F2}");
        if (MontoTransferencia > 0) partes.Add($"Transfer. ${MontoTransferencia:F2}");

        MetodoPago = string.Join(" + ", partes); // ✅ limpio, sin cambio incrustado
    }
    else
    {
        if (_metodoSimple == "Efectivo" && nudPagoCon.Value < _totalACobrar - 0.01m)
        {
            MessageBox.Show(
                $"⚠️ El monto ingresado (${nudPagoCon.Value:F2}) es menor al total (${_totalACobrar:F2}).",
                "Pago insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MetodoPago         = _metodoSimple; // ✅ limpio: "Efectivo", "Tarjeta" o "Transferencia"
        MontoEfectivo      = _metodoSimple == "Efectivo"      ? _totalACobrar : 0;
        MontoTarjeta       = _metodoSimple == "Tarjeta"       ? _totalACobrar : 0;
        MontoTransferencia = _metodoSimple == "Transferencia" ? _totalACobrar : 0;

        if (_metodoSimple == "Efectivo")
        {
            MontoRecibido   = nudPagoCon.Value;
            CambioCalculado = Math.Max(0, nudPagoCon.Value - _totalACobrar);
            MontoEfectivoEntregado = nudPagoCon.Value; // ✅ NUEVO
        }
        else
        {
            MontoRecibido   = _totalACobrar;
            CambioCalculado = 0m;
            MontoEfectivoEntregado = 0m; // ✅ NUEVO
        }
    }

    this.DialogResult = DialogResult.OK;
}
    }
}