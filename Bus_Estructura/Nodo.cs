using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bus_Estructura
{
    class Nodo
    {
        private Object dato;
        private Nodo siguiente;

        public Nodo(Object dato)
        {
            this.dato = dato;
            this.siguiente = null;
        }

        public Object Dato
        {
            get { return dato; }
            set { dato = value; }
        }

        public Nodo Siguiente
        {
            get { return siguiente; }
            set { siguiente = value; }
        }
    }
}
