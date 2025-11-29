using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bus_Estructura
{
    class EstacionDeAutobus
    {
        private Pila filaPrioritaria;
        private Cola filaRegular;
        public Pila FilaPrioritaria => filaPrioritaria;
        public Cola FilaRegular => filaRegular;

        public EstacionDeAutobus()
        {
            filaPrioritaria = new Pila();
            filaRegular = new Cola();
        }
        public void LlegadaPasajero(string nombre, bool esPrioridad)
        {
            Pasajero nuevo = new Pasajero(nombre, esPrioridad);

            if (esPrioridad)
            {
                filaPrioritaria.Agregar(nuevo);
            }
            else
            {
                filaRegular.Encolar(nuevo);
            }
        }
        public void SubirAlAutobus()
        {
            if (!filaPrioritaria.EstaVacia())
            {
                Pasajero p = (Pasajero)filaPrioritaria.Desapilar();
            }
            else if (!filaRegular.EstaVacia())
            {
                Pasajero p = (Pasajero)filaRegular.Desencolar();
            }
            else
            {
                return;
            }

        }
        public Pasajero SubirAlAutobusYDevolverPasajero()
        {
            Pasajero p = null;

            // 1. Prioridad: Revisar la Pila
            if (!filaPrioritaria.EstaVacia())
            {
                // POP de la Pila (el último prioritario que llegó)
                // Se hace un 'cast' explícito a Pasajero, ya que Desapilar devuelve Object.
                p = (Pasajero)filaPrioritaria.Desapilar();
            }
            // 2. Regular: Si la Pila está vacía, revisar la Cola
            else if (!filaRegular.EstaVacia())
            {
                // DEQUEUE de la Cola (el primer regular que llegó)
                // Se hace un 'cast' explícito a Pasajero, ya que Desencolar devuelve Object.
                p = (Pasajero)filaRegular.Desencolar();
            }

            // Si ambas están vacías, devuelve null, lo cual es manejado en el Formulario.
            return p;
        }
    }
}
