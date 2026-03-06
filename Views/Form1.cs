using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using GestionAlmacen.Controllers;

namespace GestionAlmacen
{
    public partial class Form1 : Form
    {
        private AlmacenController _controller = new AlmacenController();
        private DataGridView dgv;
        
        // Controles de la Interfaz
        private TextBox txtNomProd, txtStockIni, txtStockMin, txtPrecio;
        private TextBox txtIdMov, txtCantMov, txtUserMov;

        public Form1()
        {
            this.Text = "Gestión de Almacén - Panel de Control";
            this.Size = new Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            InitializeComponents();
            
            // Cerrar proceso al salir para evitar archivos bloqueados
            this.FormClosed += (s, e) => Environment.Exit(0);
        }

        private void InitializeComponents()
        {
            // --- PANEL SUPERIOR: CONSULTAS ---
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(45, 52, 54) };
            
            Button btnInv = CrearBoton(pnlHeader, "📋 Inventario", 20, 10, Color.White);
            Button btnAle = CrearBoton(pnlHeader, "⚠️ Alertas", 160, 10, Color.FromArgb(255, 121, 121));
            Button btnAud = CrearBoton(pnlHeader, "🔍 Auditoría", 300, 10, Color.White);

            // --- GRUPO 1: REGISTRAR NUEVO PRODUCTO ---
            GroupBox gbNuevo = new GroupBox { Text = "📦 Nuevo Producto", Location = new Point(20, 75), Size = new Size(620, 85), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtNomProd = CrearInput(gbNuevo, "Nombre:", 10, 70, 120);
            txtStockIni = CrearInput(gbNuevo, "Stock:", 200, 245, 45);
            txtStockMin = CrearInput(gbNuevo, "Mín:", 300, 335, 45);
            txtPrecio = CrearInput(gbNuevo, "Precio:", 390, 440, 60);

            Button btnAdd = new Button { Text = "Guardar", Location = new Point(515, 25), Size = new Size(85, 35), BackColor = Color.LightBlue, FlatStyle = FlatStyle.Flat };
            gbNuevo.Controls.Add(btnAdd);

            // --- GRUPO 2: MOVIMIENTOS Y ELIMINACIÓN ---
            GroupBox gbMov = new GroupBox { Text = "⚙️ Operaciones sobre ID", Location = new Point(650, 75), Size = new Size(420, 85), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtIdMov = CrearInput(gbMov, "ID:", 10, 35, 40);
            txtCantMov = CrearInput(gbMov, "Cant:", 85, 125, 40);
            txtUserMov = CrearInput(gbMov, "User:", 175, 215, 60); txtUserMov.Text = "Admin";

            Button btnIn = new Button { Text = "Entrada", Location = new Point(285, 18), Size = new Size(60, 28), BackColor = Color.LightGreen };
            Button btnOut = new Button { Text = "Salida", Location = new Point(350, 18), Size = new Size(60, 28), BackColor = Color.LightCoral };
            Button btnDel = new Button { Text = "Eliminar", Location = new Point(285, 48), Size = new Size(125, 28), BackColor = Color.FromArgb(232, 67, 147), ForeColor = Color.White };
            gbMov.Controls.AddRange(new Control[] { btnIn, btnOut, btnDel });

            // --- DATA GRID ---
            dgv = new DataGridView { 
                Location = new Point(20, 180), Size = new Size(1050, 410), 
                ReadOnly = true, BackgroundColor = Color.White, 
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false
            };

            // --- EVENTOS ---
            btnInv.Click += (s, e) => dgv.DataSource = _controller.ListarProductos();
            btnAle.Click += (s, e) => dgv.DataSource = _controller.ListarAlertas();
            btnAud.Click += (s, e) => dgv.DataSource = _controller.ListarMovimientos();

            btnAdd.Click += (s, e) => {
                try {
                    _controller.RegistrarProducto(txtNomProd.Text, int.Parse(txtStockIni.Text), int.Parse(txtStockMin.Text), decimal.Parse(txtPrecio.Text));
                    MessageBox.Show("¡Producto guardado!");
                    dgv.DataSource = _controller.ListarProductos();
                } catch (Exception ex) { MessageBox.Show("Error: Verifica que los campos numéricos sean válidos."); }
            };

            btnIn.Click += (s, e) => AccionMovimiento("Entrada");
            btnOut.Click += (s, e) => AccionMovimiento("Salida");

            btnDel.Click += (s, e) => {
                if (string.IsNullOrEmpty(txtIdMov.Text)) {
                    MessageBox.Show("Selecciona un producto primero.");
                    return;
                }

                string usuario = txtUserMov.Text;
                var res = MessageBox.Show($"¿Seguro que deseas eliminar el producto {txtIdMov.Text}? Esta acción quedará registrada a nombre de {usuario}.", 
                                        "Confirmar Eliminación Total", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                
                if (res == DialogResult.Yes) {
                    try {
                        // Pasamos el ID y el Usuario al controlador
                        _controller.EliminarProducto(int.Parse(txtIdMov.Text), usuario);
                        
                        MessageBox.Show("Producto y su historial eliminados correctamente.");
                        dgv.DataSource = _controller.ListarProductos();
                        txtIdMov.Clear();
                    } catch (Exception ex) {
                        MessageBox.Show("Error al eliminar: " + ex.Message);
                    }
                }
            };

  
            dgv.CellClick += (s, e) => {
                if (e.RowIndex >= 0) txtIdMov.Text = dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
            };

            this.Controls.AddRange(new Control[] { pnlHeader, gbNuevo, gbMov, dgv });
        }

        // --- MÉTODOS AUXILIARES ---
        private Button CrearBoton(Control p, string t, int x, int y, Color c) {
            Button b = new Button { Text = t, Location = new Point(x, y), Size = new Size(130, 40), BackColor = c, FlatStyle = FlatStyle.Flat };
            p.Controls.Add(b); return b;
        }

        private TextBox CrearInput(Control p, string t, int xL, int xT, int w) {
            p.Controls.Add(new Label { Text = t, Location = new Point(xL, 30), AutoSize = true });
            TextBox tb = new TextBox { Location = new Point(xT, 28), Width = w };
            p.Controls.Add(tb); return tb;
        }

        private void AccionMovimiento(string tipo) {
            try {
                _controller.RegistrarMovimiento(int.Parse(txtIdMov.Text), int.Parse(txtCantMov.Text), tipo, txtUserMov.Text);
                dgv.DataSource = _controller.ListarProductos();
            } catch { MessageBox.Show("Error en la operación. Revisa el ID y Stock."); }
        }
    }
}