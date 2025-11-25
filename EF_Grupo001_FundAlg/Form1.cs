using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EF_Grupo001_FundAlg
{
    public partial class Form1 : Form
    {
        List<G1_Cliente> G1_listaClientes = new List<G1_Cliente>();
        List<G1_Producto> G1_listaProductos = new List<G1_Producto>();
        public Form1()
        {
            InitializeComponent();
            G1_listaClientes = G1_Archivo.CargarClientes();
            G1_listaProductos = G1_Archivo.CargarProductos();

            dgvClientes.DataSource = G1_listaClientes;
            dgvProductos.DataSource = G1_listaProductos;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textApellidos_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrarProducto_Click(object sender, EventArgs e)
        {
            if (!G1_Validar.G1_SoloLetras(txtCategoria.Text))
            {
                MessageBox.Show("La categoría debe ser solo letras");
                return;
            }

            if (!G1_Validar.G1_SoloNumeros(txtCodigo.Text))
            {
                MessageBox.Show("El código debe ser numérico");
                return;
            }

            G1_listaProductos.Add(new G1_Producto
            {
                G1_codigo = txtCodigo.Text,
                G1_nombre = txtNombreProducto.Text,
                G1_categoria = txtCategoria.Text,
                G1_precio = double.Parse(txtPrecio.Text)
            });

            dgvProductos.DataSource = null;
            dgvProductos.DataSource = G1_listaProductos;

            G1_Archivo.GuardarProductos(G1_listaProductos);
        }

        private void btnRegistrarCliente_Click(object sender, EventArgs e)
        {
            string nombres = txtNombres.Text.Trim();
            string apellidos = txtApellidos.Text.Trim();
            string dni = txtDni.Text.Trim();
            string celular = txtCelular.Text.Trim();

            if (!G1_Validar.G1_SoloLetras(nombres)) { MessageBox.Show("Nombres solo letras."); txtNombres.Focus(); return; }
            if (!G1_Validar.G1_SoloLetras(apellidos)) { MessageBox.Show("Apellidos solo letras."); txtApellidos.Focus(); return; }

            // Normalizar recursivamente (elimino espacios/guiones y recorto si es necesario)
            string dniNormal = G1_Validar.G1_NormalizarDniRecursivo(dni);
            if (string.IsNullOrEmpty(dniNormal))
            {
                MessageBox.Show("DNI inválido. Debe tener 8 dígitos (solo números).");
                txtDni.Focus();
                return;
            }

            string celularNormal = G1_Validar.G1_NormalizarCelularRecursivo(celular);
            if (string.IsNullOrEmpty(celularNormal))
            {
                MessageBox.Show("Celular inválido. Debe tener 9 dígitos (solo números).");
                txtCelular.Focus();
                return;
            }

            // usar dniNormal y celularNormal para guardar
            G1_listaClientes.Add(new G1_Cliente
            {
                G1_nombres = nombres,
                G1_apellidos = apellidos,
                G1_dni = dniNormal,
                G1_celular = celularNormal
            });

            dgvClientes.DataSource = null;
            dgvClientes.DataSource = G1_listaClientes;

            G1_Archivo.GuardarClientes(G1_listaClientes);
        }

        private void btnComprar_Click(object sender, EventArgs e)
        {
            int cliIndex = dgvClientes.CurrentRow.Index;
            int prodIndex = dgvProductos.CurrentRow.Index;

            var cliente = G1_listaClientes[cliIndex];
            var producto = G1_listaProductos[prodIndex];

            cliente.G1_compras.Add(producto);

            lblTotal.Text = "Total: S/ " + cliente.G1_TotalGastado().ToString("0.00");
        }
    }
}
