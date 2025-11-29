using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace EF_Grupo001_FundAlg
{
    public partial class Form1 : Form
    {
        //listas de productos y clientes

        List<G1_Cliente> G1_listaClientes = new List<G1_Cliente>();
        List<G1_Producto> G1_listaProductos = new List<G1_Producto>();
        public Form1()
        {
            InitializeComponent();

            //aqui lee los archivos (txt) de la clase archivos 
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

        //este boton es para registrar a los clientes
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

        //este boton es para registrar los productos

        private void btnRegistrarProducto_Click(object sender, EventArgs e)
        {
            //excepciones
            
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

            //excepcion para no negativos xd

            double precio;

            if (!double.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("El precio debe ser un número válido.");
                return;
            }

            if (precio < 0)
            {
                MessageBox.Show("El precio no puede ser negativo.");
                return;
            }

            //guardado del producto

            G1_listaProductos.Add(new G1_Producto
            {
                G1_codigo = txtCodigo.Text,
                G1_nombre = txtNombreProducto.Text,
                G1_categoria = txtCategoria.Text,
                G1_precio = precio
            });

            dgvProductos.DataSource = null;
            dgvProductos.DataSource = G1_listaProductos;

            G1_Archivo.GuardarProductos(G1_listaProductos);
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        //este es el boton de asignar y comprar, se selecciona cliente, el producto y aparece el precio. Ademas de sumarse asuotmaticamente el cargo si se eligen mas productos
        private void btnComprar_Click_1(object sender, EventArgs e)
        {
            int cliIndex = dgvClientes.CurrentRow.Index;
            int prodIndex = dgvProductos.CurrentRow.Index;

            var cliente = G1_listaClientes[cliIndex];
            var producto = G1_listaProductos[prodIndex];

            cliente.G1_compras.Add(producto);

            lblTotal.Text = "Total: S/ " + cliente.G1_TotalGastado().ToString("0.00");
        }

        // Para el refresher xd eliminar todo
        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            G1_listaClientes.Clear();
            G1_listaProductos.Clear();

            File.WriteAllText("cliente.txt", "");
            File.WriteAllText("producto.txt", "");

            dgvClientes.DataSource = null;
            dgvProductos.DataSource = null;

            dgvClientes.DataSource = G1_listaClientes;
            dgvProductos.DataSource = G1_listaProductos;

            lblTotal.Text = "Total: S/. 0.00";

            MessageBox.Show("Listas y archivos limpiados correctamente");
        }
    }
}
