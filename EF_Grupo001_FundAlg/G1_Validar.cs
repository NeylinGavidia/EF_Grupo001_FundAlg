using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace EF_Grupo001_FundAlg
{
    public class G1_Validar
    {
        public static string G1_NormalizarDniRecursivo(string valor)
        {
            if (valor == null) return "";
            // eliminar todo lo que no sea dígito
            string soloDigitos = Regex.Replace(valor, @"\D", "");

            if (soloDigitos.Length == 8) return soloDigitos;
            if (soloDigitos.Length > 8) return G1_NormalizarDniRecursivo(soloDigitos.Substring(0, 8));
            // si hay menos de 8, devolvemos vacío para indicar que no está completo
            return "";
        }

        // Validación recursiva Celular
        public static string G1_NormalizarCelularRecursivo(string valor)
        {
            if (valor == null) return "";
            string soloDigitos = Regex.Replace(valor, @"\D", "");

            if (soloDigitos.Length == 9) return soloDigitos;
            if (soloDigitos.Length > 9) return G1_NormalizarCelularRecursivo(soloDigitos.Substring(0, 9));
            return "";
        }

        public static bool G1_SoloLetras(string texto)
           => !string.IsNullOrEmpty(texto) && Regex.IsMatch(texto, @"^[a-zA-ZÁÉÍÓÚáéíóúÑñ ]+$");

        public static bool G1_SoloNumeros(string texto)
            => !string.IsNullOrEmpty(texto) && Regex.IsMatch(texto, @"^[0-9]+$");
    }
}
