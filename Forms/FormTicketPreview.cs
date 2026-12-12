using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace TacosElRemolque.Forms
{
    public partial class FormTicketPreview : Form
    {
        private RichTextBox rtbContenido = null!;
        private Button btnImprimirReal = null!;
        private Button btnCerrarVentana = null!;
public bool Impreso { get; private set; } 
        public FormTicketPreview(string textoTicket)
        {
            ConfigurarInterfazDeImpresion(textoTicket);
        }

        private void ConfigurarInterfazDeImpresion(string textoTicket)
        {
            this.Text = "Vista Previa de Impresión - Tacos El Remolque";
            this.Size = new Size(480, 720);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MinimizeBox = false;
            this.MaximizeBox = false;

            this.Controls.Clear();

            TableLayoutPanel mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 86f));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 14f));
            this.Controls.Add(mainLayout);

            // ============================================================
            // ÁREA DEL TICKET (Vista Previa) - AHORA USA 10
            // ============================================================
            rtbContenido = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.FromArgb(253, 253, 240),
                ForeColor = Color.Black,
                // ✅ AHORA USA 10 (tamaño aumentado)
                Font = new Font("Consolas", 10, FontStyle.Bold),
                Text = textoTicket,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(15)
            };
            mainLayout.Controls.Add(rtbContenido, 0, 0);

            // ============================================================
            // PANEL DE BOTONES
            // ============================================================
            TableLayoutPanel buttonLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65f));
            buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35f));
            mainLayout.Controls.Add(buttonLayout, 0, 1);

            btnImprimirReal = new Button
            {
                Text = "🖨️ MANDAR A IMPRESORA",
                Dock = DockStyle.Fill,
                BackColor = Color.MediumSeaGreen,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnImprimirReal.Click += ActionMandarAImpresora_Click;
            buttonLayout.Controls.Add(btnImprimirReal, 0, 0);

            btnCerrarVentana = new Button
            {
                Text = "Cerrar",
                Dock = DockStyle.Fill,
                BackColor = Color.IndianRed,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCerrarVentana.Click += (s, e) => this.Close();
            buttonLayout.Controls.Add(btnCerrarVentana, 1, 0);
        }

        // ============================================================
        // IMPRIMIR DESDE VISTA PREVIA
        // ============================================================
        private void ActionMandarAImpresora_Click(object? sender, EventArgs e)
{
    PrintDocument pd = new PrintDocument();

    Font printFont = new Font("Consolas", 12, FontStyle.Bold);

    pd.PrintPage += (sPage, ePage) =>
    {
        if (ePage.Graphics != null)
        {
            ePage.Graphics.DrawString(rtbContenido.Text, printFont, Brushes.Black, 10, 10);
        }
    };

    PrintDialog prntDlg = new PrintDialog { Document = pd };
    if (prntDlg.ShowDialog() == DialogResult.OK)
    {
        pd.Print();
        Impreso = true;   // ✅ NUEVA
        MessageBox.Show("¡Orden enviada con éxito a la impresora de tickets!", "Impresión", MessageBoxButtons.OK, MessageBoxIcon.Information);
        this.Close();
    }
}
    }
}