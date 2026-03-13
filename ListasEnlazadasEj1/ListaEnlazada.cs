using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListasEnlazadasEj1
{
    internal class ListaEnlazada
    {

        private Nodo cabeza = null;

        public void InsertarInicio(int id, string nom, string desc)
        {
            Nodo nuevo = new Nodo(id, nom, desc);
            nuevo.Siguiente = cabeza;
            cabeza = nuevo;
        }

        public void InsertarFinal(int id, string nom, string desc)
        {
            Nodo nuevo = new Nodo(id, nom, desc);
            if (cabeza == null)
            {
                cabeza = nuevo;
                return;
            }
            Nodo actual = cabeza;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevo;
        }

        public void InsertarMedio(int id, string nom, string desc)
        {
            if (cabeza == null || cabeza.Siguiente == null)
            {
                InsertarFinal(id, nom, desc);
                return;
            }

            int contador = 0;
            Nodo temp = cabeza;
            while (temp != null) { contador++; temp = temp.Siguiente; }

            int mitad = contador / 2;
            Nodo actual = cabeza;
            for (int i = 0; i < mitad - 1; i++) { actual = actual.Siguiente; }

            Nodo nuevo = new Nodo(id, nom, desc);
            nuevo.Siguiente = actual.Siguiente;
            actual.Siguiente = nuevo;
        }

        public bool Eliminar(int id)
        {
            if (cabeza == null) return false;

            if (cabeza.Id == id)
            {
                cabeza = cabeza.Siguiente;
                return true;
            }

            Nodo actual = cabeza;
            while (actual.Siguiente != null && actual.Siguiente.Id != id)
            {
                actual = actual.Siguiente;
            }

            if (actual.Siguiente != null)
            {
                actual.Siguiente = actual.Siguiente.Siguiente;
                return true;
            }
            return false;
        }

        public Nodo Buscar(int id)
        {
            Nodo actual = cabeza;
            while (actual != null)
            {
                if (actual.Id == id) return actual;
                actual = actual.Siguiente;
            }
            return null;
        }

        public Nodo GetCabeza()
        {
            return cabeza;
        }

    }
}