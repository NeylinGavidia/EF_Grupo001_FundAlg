using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Grupo001_FundAlg
{
    public class G1_Archivo
    {
        public static void GuardarClientes(List<G1_Cliente> lista)
        {
            using (StreamWriter sw = new StreamWriter("cliente.txt"))
            {
                foreach (var c in lista)
                {
                    sw.WriteLine($"{c.G1_nombres}|{c.G1_apellidos}|{c.G1_dni}|{c.G1_celular}");
                }
            }
        }

        public static List<G1_Cliente> CargarClientes()
        {
            List<G1_Cliente> lista = new List<G1_Cliente>();

            if (!File.Exists("cliente.txt")) return lista;

            using (StreamReader sr = new StreamReader("cliente.txt"))
            {
                string linea;
                while ((linea = sr.ReadLine()) != null)
                {
                    string[] v = linea.Split('|');
                    lista.Add(new G1_Cliente
                    {
                        G1_nombres = v[0],
                        G1_apellidos = v[1],
                        G1_dni = v[2],
                        G1_celular = v[3]
                    });
                }
            }
            return lista;
        }

        public static void GuardarProductos(List<G1_Producto> lista)
        {
            using (StreamWriter sw = new StreamWriter("producto.txt"))
            {
                foreach (var p in lista)
                {
                    sw.WriteLine($"{p.G1_codigo}|{p.G1_nombre}|{p.G1_categoria}|{p.G1_precio}");
                }
            }
        }

        public static List<G1_Producto> CargarProductos()
        {
            List<G1_Producto> lista = new List<G1_Producto>();

            if (!File.Exists("producto.txt")) return lista;

            using (StreamReader sr = new StreamReader("producto.txt"))
            {
                string linea;
                while ((linea = sr.ReadLine()) != null)
                {
                    string[] v = linea.Split('|');
                    lista.Add(new G1_Producto
                    {
                        G1_codigo = v[0],
                        G1_nombre = v[1],
                        G1_categoria = v[2],
                        G1_precio = double.Parse(v[3])
                    });
                }
            }

            return lista;
        }
    }
}
