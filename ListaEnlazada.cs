using System;

namespace ProyectoListas
{
    public class ListaEnlazada
    {
        private Nodo cabeza;
        private int contador;
        
        public ListaEnlazada()
        {
            cabeza = null;
            contador = 0;
        }
        
        // Método común para ambos ejercicios
        public void Agregar(int dato)
        {
            Nodo nuevo = new Nodo(dato);
            
            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                Nodo actual = cabeza;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = nuevo;
            }
            contador++;
        }
        
        public void Mostrar()
        {
            if (cabeza == null)
            {
                Console.WriteLine("Lista vacía");
                return;
            }
            
            Nodo actual = cabeza;
            Console.Write("Lista: ");
            while (actual != null)
            {
                Console.Write(actual.Dato + " -> ");
                actual = actual.Siguiente;
            }
            Console.WriteLine("null");
        }
        
        public int ContarElementos()
        {
            return contador;
        }
    }
}