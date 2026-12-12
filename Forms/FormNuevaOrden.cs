using System;
using System.Drawing;
using System.Windows.Forms;

namespace TacosElRemolque.Forms
{
    public class FormNuevaOrden : Form
    {
        public string NumeroMesa { get; private set; } = "Para Llevar";
        public string NombreCliente => txtNombre.Text;

        // Declaración de controles
        private TextBox txtNombre = new TextBox { Location = new Point(20, 105), Width = 280, Visible = false };
        private Label lblNombre = new Label { Text = "Nombre del cliente:", Location = new Point(20, 85), AutoSize = true, Visible = false };

        public FormNuevaOrden()
        {
            Text = "Nueva Orden";
            Size = new Size(340, 240);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lbl = new Label
            {
                Text = "Tipo de servicio:",
                Location = new Point(20, 25),
                AutoSize = true
            };

            var cbo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(20, 50),
                Width = 280
            };
            cbo.Items.AddRange(new[] {
                "Para Llevar", "A Domicilio",
                "Mesa 1","Mesa 2","Mesa 3","Mesa 4","Mesa 5",
                "Mesa 6","Mesa 7","Mesa 8","Mesa 9","Mesa 10"
            });

            // Función para mostrar/ocultar el nombre
            void ActualizarVisibilidad() 
            {
                string seleccion = cbo.SelectedItem?.ToString() ?? "";
                bool mostrar = (seleccion == "Para Llevar" || seleccion == "A Domicilio");
                lblNombre.Visible = mostrar;
                txtNombre.Visible = mostrar;
            }

            // Asignamos el evento
            cbo.SelectedIndexChanged += (s, e) => ActualizarVisibilidad();

            // Seleccionamos "Para Llevar" por defecto
            cbo.SelectedIndex = 0;
            
            // Ejecutamos la función para que se vea al abrir
            ActualizarVisibilidad(); 

            var btnOk = new Button
            {
                Text = "Crear Orden",
                Location = new Point(20, 145),
                Width = 280,
                Height = 40,
                BackColor = Color.FromArgb(0, 150, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            
            btnOk.Click += (s, e) =>
            {
                NumeroMesa = cbo.SelectedItem?.ToString() ?? "Para Llevar";
            };

            // ESTA ES LA LÍNEA MÁS IMPORTANTE. 
            // Si falta alguno de estos nombres aquí, no se verá en pantalla:
            Controls.AddRange(new Control[] { lbl, cbo, lblNombre, txtNombre, btnOk });
            
            AcceptButton = btnOk;
        }
    }
}
