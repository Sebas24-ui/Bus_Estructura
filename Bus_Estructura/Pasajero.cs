using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bus_Estructura
{
    class Pasajero
    {
        public string Nombre { get; set; }
        public bool EsPrioritario { get; set; }

        public Pasajero(string nombre, bool esPrioritario)
        {
            Nombre = nombre;
            EsPrioritario = esPrioritario;
        }

        public override string ToString()
        {
            if (EsPrioritario)
            {
                return "Nombre: " + Nombre + ", Prioritario: Sí";
            }
            else
            {
                return "Nombre: " + Nombre + ", Prioritario: No";
            }

        }
    }
}
