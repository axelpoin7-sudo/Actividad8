using System;
using System.Windows.Forms;
using System.Drawing;
using GestionAlmacen.Controllers;

namespace GestionAlmacen
{
    public partial class Form1 : Form
    {
        private AlmacenController _controller = new AlmacenController();
        private DataGridView dgv;

        public Form1()
        {
            this.Text = "Gestión Almacén Universidad - MVC";
            this.Size = new Size(800, 500);

            // Botones de la interfaz
            Button btnCargar = new Button { Text = "Ver Inventario", Location = new Point(20, 20), Size = new Size(120, 40) };
            Button btnAlertas = new Button { Text = "Alertas Stock", Location = new Point(150, 20), Size = new Size(120, 40), BackColor = Color.LightSalmon };
            Button btnAudit = new Button { Text = "Auditoría", Location = new Point(280, 20), Size = new Size(120, 40) };

            dgv = new DataGridView { Location = new Point(20, 80), Size = new Size(740, 350), ReadOnly = true };

            // Eventos
            btnCargar.Click += (s, e) => dgv.DataSource = _controller.ListarProductos();
            btnAlertas.Click += (s, e) => dgv.DataSource = _controller.ListarAlertas();
            btnAudit.Click += (s, e) => dgv.DataSource = _controller.ListarMovimientos();

            this.Controls.AddRange(new Control[] { btnCargar, btnAlertas, btnAudit, dgv });
        }
    }
}