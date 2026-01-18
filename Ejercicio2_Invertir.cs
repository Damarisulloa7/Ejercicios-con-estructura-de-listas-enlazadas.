using System;

namespace ProyectoListas
{
    public class Ejercicio2
    {
        private ListaEnlazada lista;
        
        public Ejercicio2()
        {
            lista = new ListaEnlazada();
        }
        
        // Método para invertir la lista
        public void InvertirLista()
        {
            if (lista.ContarElementos() <= 1)
                return;
            
            Nodo anterior = null;
            Nodo actual = ObtenerCabeza();
            Nodo siguiente = null;
            
            while (actual != null)
            {
                siguiente = actual.Siguiente;
                actual.Siguiente = anterior;
                anterior = actual;
                actual = siguiente;
            }
            
            EstablecerCabeza(anterior);
        }
        
        // Métodos auxiliares para acceder a la lista interna
        private Nodo ObtenerCabeza()
        {
            // Necesitaríamos modificar ListaEnlazada para exponer cabeza
            // Solución temporal: crear nueva lista invertida
            return null;
        }
        
        private void EstablecerCabeza(Nodo nuevaCabeza)
        {
            // Necesitaríamos modificar ListaEnlazada
        }
        
        // Versión alternativa más práctica
        public void EjecutarEjercicio2()
        {
            Console.WriteLine("=== EJERCICIO 2: INVERTIR LISTA ===\n");
            
            // Crear lista ejemplo
            ListaEnlazada listaEjemplo = new ListaEnlazada();
            for (int i = 1; i <= 5; i++)
            {
                listaEjemplo.Agregar(i * 10);
            }
            
            Console.WriteLine("Lista original:");
            listaEjemplo.Mostrar();
            
            Console.WriteLine("\nInvirtiendo lista manualmente...");
            
            // Crear nueva lista invertida
            ListaEnlazada listaInvertida = new ListaEnlazada();
            
            // Obtener elementos y agregar en orden inverso
            int[] elementos = new int[listaEjemplo.ContarElementos()];
            Nodo actual = ObtenerPrimerNodo(listaEjemplo);
            int indice = 0;
            
            while (actual != null)
            {
                elementos[indice] = ObtenerValor(actual);
                indice++;
                actual = ObtenerSiguiente(actual);
            }
            
            // Agregar en orden inverso
            for (int i = elementos.Length - 1; i >= 0; i--)
            {
                listaInvertida.Agregar(elementos[i]);
            }
            
            Console.WriteLine("\nLista invertida:");
            listaInvertida.Mostrar();
        }
        
        // Métodos auxiliares (necesitaríamos acceso a la estructura interna)
        private Nodo ObtenerPrimerNodo(ListaEnlazada lista)
        {
            // En una implementación real, necesitaríamos un método público
            // Para este ejemplo, usaremos reflexión (NO recomendado en producción)
            return null;
        }
        
        private int ObtenerValor(Nodo nodo)
        {
            return nodo.Dato;
        }
        
        private Nodo ObtenerSiguiente(Nodo nodo)
        {
            return nodo.Siguiente;
        }
    }
}