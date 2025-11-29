using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bus_Estructura
{
    class Pila
    {
        Nodo cima;
        public Pila()
        {
            this.cima = null;
        }
        public bool EstaVacia()
        {
            return cima == null;
        }

        public void Agregar(Object info)
        {
            Nodo nuevoNodo = new Nodo(info);
            if (cima == null)
            {
                cima = nuevoNodo;
            }
            else
            {
                nuevoNodo.Siguiente = cima;
                cima = nuevoNodo;
            }
        }
        public Object Desapilar()
        {
            if (EstaVacia())
            {
                return null;
            }

            Object valorRetornado = cima.Dato;
            cima = cima.Siguiente;
            return valorRetornado;
        }
        public Object Mirar()
        {
            if (EstaVacia())
            {
                return null;
            }
            return cima.Dato;
        }
        /*public void Imprimir()
        {
            Nodo actual = cima;
            while (actual != null)
            { 
                actual = actual.Siguiente;
                actual.ToString();
            }
        }*/
        public System.Collections.ArrayList GetContenido()
        {
            System.Collections.ArrayList listaContenido = new System.Collections.ArrayList();
            Nodo actual = cima;
            while (actual != null)
            {
                // La Pila se recorre del más nuevo (cima) al más viejo.
                listaContenido.Add(actual.Dato);
                actual = actual.Siguiente;
            }
            return listaContenido;
        }
    }
}
