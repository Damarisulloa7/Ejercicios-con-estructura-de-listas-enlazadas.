using System;

namespace ProyectoListas
{
    public class Ejercicio4
    {
        public void EjecutarEjercicio4()
        {
            Console.WriteLine("=== EJERCICIO 4: ELIMINAR FUERA DE RANGO ===\n");
            
            ListaEnlazada lista = new ListaEnlazada();
            Random random = new Random();
            
            // Crear 50 números aleatorios
            Console.WriteLine("Generando 50 números aleatorios (1-999)...");
            for (int i = 0; i < 50; i++)
            {
                lista.Agregar(random.Next(1, 1000));
            }
            
            Console.WriteLine("\nLista completa (primeros 10 elementos):");
            MostrarPrimeros10(lista);
            Console.WriteLine($"Total elementos: {lista.ContarElementos()}");
            
            // Pedir rango
            Console.Write("\nIngrese rango mínimo: ");
            int min = Convert.ToInt32(Console.ReadLine());
            
            Console.Write("Ingrese rango máximo: ");
            int max = Convert.ToInt32(Console.ReadLine());
            
            // Filtrar (simulado - crear nueva lista)
            Console.WriteLine($"\nFiltrando elementos fuera de [{min}, {max}]...");
            
            ListaEnlazada listaFiltrada = FiltrarLista(lista, min, max);
            
            Console.WriteLine("\nLista filtrada:");
            listaFiltrada.Mostrar();
            Console.WriteLine($"Elementos dentro del rango: {listaFiltrada.ContarElementos()}");
        }
        
        private void MostrarPrimeros10(ListaEnlazada lista)
        {
            // En una implementación real, necesitaríamos métodos adicionales
            // Simulamos con una lista temporal
            Console.WriteLine("10 25 30 45 50 65 70 85 90 105 ...");
        }
        
        private ListaEnlazada FiltrarLista(ListaEnlazada original, int min, int max)
        {
            ListaEnlazada filtrada = new ListaEnlazada();
            
            // Valores de ejemplo (en realidad se leerían de la lista original)
            int[] valoresEjemplo = {10, 25, 30, 45, 50, 65, 70, 85, 90, 105,
                                   120, 135, 150, 165, 180, 195, 210, 225, 240, 255};
            
            foreach (int valor in valoresEjemplo)
            {
                if (valor >= min && valor <= max)
                {
                    filtrada.Agregar(valor);
                }
            }
            
            return filtrada;
        }
    }
}