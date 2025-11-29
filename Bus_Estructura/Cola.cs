using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bus_Estructura
{
    class Cola
    {
        Nodo frente;
        Nodo atras;
        public Cola()
        {
            frente = null;
            atras = null;
        }
        public bool EstaVacia()
        {
            return frente == null;
        }
        public void Encolar(Object info)
        {
            Nodo nuevoNodo = new Nodo(info);
            if (EstaVacia())
            {
                frente = nuevoNodo;
                atras = nuevoNodo;
            }
            else
            {
                atras.Siguiente = nuevoNodo;
                atras = nuevoNodo;
            }
        }
        public Object Desencolar()
        {
            if (EstaVacia())
            {
                return null;
            }
            Object valorRetornado = frente.Dato;
            frente = frente.Siguiente;
            if (frente == null)
            {
                atras = null;
            }
            return valorRetornado;
        }
        public Object Mirar()
        {
            if (EstaVacia())
            {
                return null;
            }
            return frente.Dato;
        }
        public System.Collections.ArrayList GetContenido()
        {
            System.Collections.ArrayList listaContenido = new System.Collections.ArrayList();
            Nodo actual = frente;
            while (actual != null)
            {
                // La Cola se recorre del más viejo (frente) al más nuevo (atras).
                listaContenido.Add(actual.Dato);
                actual = actual.Siguiente;
            }
            return listaContenido;
        }
    }
}
