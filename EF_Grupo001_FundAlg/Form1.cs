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

            try
            {
                // para validar nombre y además acortado y limpio con el throw
                if (!G1_Validar.G1_SoloLetras(nombres))
                    throw new Exception("Los nombres deben contener solo letras.");

                // para apeellidos
                if (!G1_Validar.G1_SoloLetras(apellidos))
                    throw new Exception("Los apellidos deben contener solo letras.");

                // para DNI (solo números y largo exacto), esto funciona con recursividad
                string dniNormal = G1_Validar.G1_recursivodni(dni);
                if (txtDni.Text.Length != 8)
                {
                    MessageBox.Show("El DNI debe tener 8 dígitos.");
                    return;
                }

                // para celular, esto funciona con recursividad
                string celularNormal = G1_Validar.G1_recursivocel(celular);
                if (txtCelular.Text.Length != 9)
                {
                    MessageBox.Show("El celular debe tener 9 dígitos.");
                    return;
                }

                //esto es para que no se repitan los DNI y Celular

                foreach (G1_Cliente cli in G1_listaClientes)
                {
                    if (cli.G1_dni == dni)
                        throw new Exception("El DNI ya está registrado.");

                    if (cli.G1_celular == celular)
                        throw new Exception("El celular ya está registrado.");
                }

                // Revisa las excepciones y si todo lo cumple esta okey xd y lo ñade
                G1_listaClientes.Add(new G1_Cliente
                {
                    G1_nombres = nombres,
                    G1_apellidos = apellidos,
                    G1_dni = dniNormal,
                    G1_celular = celularNormal
                });

                //para guardar los datos en el tipo lista (datagridview) que es la de clientes

                dgvClientes.DataSource = null;
                dgvClientes.DataSource = G1_listaClientes;

                // Guardar archivo
                G1_Archivo.GuardarClientes(G1_listaClientes);
                MessageBox.Show("Cliente registrad@ correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //este boton es para registrar los productos

        private void btnRegistrarProducto_Click(object sender, EventArgs e)
        {
            string categoria = txtCategoria.Text.Trim();
            string codigo = txtCodigo.Text.Trim();
            string nombre = txtNombreProducto.Text.Trim();
            string precioTexto = txtPrecio.Text.Trim();

            //excepciones

            //para que sea solo letras en la categoría
            try
            {
                // el throw new es para ahcer una excepcion mas limpia y no permita la continuacion o errores
                if (!G1_Validar.G1_SoloLetras(categoria))
                    throw new Exception("La categoría debe contener solo letras.");

                //para que sea solo numeros en el codigo sin negativos

                if (!G1_Validar.G1_SoloNumeros(codigo))
                    throw new Exception("El código debe ser completamente numérico.");

                if (int.Parse(codigo) < 0)
                    throw new Exception("El código no puede ser negativo.");

                //excepcion para no negativos en precio xd

                double precio = double.Parse(txtPrecio.Text);

                if (precio <= 0)
                {
                    MessageBox.Show("El precio no puede ser negativo ni nulo.");
                    return;
                }
                // para que no se repita el código

                foreach (G1_Producto p in G1_listaProductos)
                {
                    if (p.G1_codigo == codigo)
                        throw new Exception("El código ya está registrado.");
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

                MessageBox.Show("Producto registrado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            //para que se muestre y guarde en el cuadro tipo lista (para el datagridview)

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
           //Sleccionar clientes
            
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debes seleccionar un cliente antes de comprar. Use la flecha de la izquierda en la fila que desea elegir");
                return;
            }

            // selección en productos

            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debes seleccionar un producto para comprar. Use la flecha de la izquierda en la fila que desea elegir");
                return;
            }

            //ambas asignaciones para el dialogo. debe ser el current para hacer click en cualquier celda sino, puede error por excepciones del systema si se selecciona con slectionindex (numero)

            int cliasig = dgvClientes.CurrentRow.Index;
            int prodasig = dgvProductos.CurrentRow.Index;

            var cliente = G1_listaClientes[cliasig];
            var producto = G1_listaProductos[prodasig];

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
