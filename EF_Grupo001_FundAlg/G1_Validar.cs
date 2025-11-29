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
        //esto es para la funcion que se usaran en varias partes del form 1, donde solo se pida letras, como bombre apielldos, etc.
        public static bool G1_SoloLetras(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return false;

            foreach (char c in texto)
            {
                if (!char.IsLetter(c) && c != ' ')
                    return false;
            }
            return true;
        }

        //lo mismo de arriba xd pero para numeros, es char porque queremos que se revise digito por idigto
        public static bool G1_SoloNumeros(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return false;

            foreach (char c in texto)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }

        //recursividad para el dni
        public static string G1_recursivodni(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return "";

            string solo = "";
            foreach (char c in valor)
            {
                if (char.IsDigit(c))
                    solo += c;
            }

            // solo admite 8 digiitos, aqui se llama asi mismo. Condiciones sino es 8 no lo acepta y lanza las excepciones del form1

            if (solo.Length == 8)
            {
                return solo;
            }
            //esta recursividad solo se encarga de asegurarse de que existan la cantidad de digitos pedidos pero aun asi debe hacerse una excepcion que complemente, porque sino solo recorta el dni mas no alerta de su hay mas cantidad de numeros
            if (solo.Length > 8)
            {
                return G1_recursivodni(solo.Substring(0, solo.Length - 1));
            }

            return "";
        }

        public static string G1_recursivocel(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return "";
            }

            string solo = "";

            foreach (char c in valor)
            {
                if (char.IsDigit(c))
                {
                    solo += c;
                }
            }

            //lo mismo del dni pero con los 9 numeros del cel

            if (solo.Length == 9)
            {
                return solo;
            }
            //esto se regula con las excepciones, como se explica en el del dni. Revisenlo

            if (solo.Length > 9)
            {
                return G1_recursivocel(solo.Substring(0, solo.Length - 1));
            }

            return "";
        }
    }
}
