using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Grupo001_FundAlg
{
    public class G1_Cliente
    {
        public string G1_nombres { get; set; }
        public string G1_apellidos { get; set; }
        public string G1_dni { get; set; }
        public string G1_celular { get; set; }
        public List<G1_Producto> G1_compras { get; set; } = new List<G1_Producto>();

        public double G1_TotalGastado()
        {
            double total = 0;
            foreach (var p in G1_compras)
                total += p.G1_precio;
            return total;
        }
    }
}
