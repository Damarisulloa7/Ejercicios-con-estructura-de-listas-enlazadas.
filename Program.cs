using System;

namespace ProyectoListas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Proyecto: 2 Ejercicios de Listas Enlazadas";
            
            Console.WriteLine("╔════════════════════════════════════════════════╗");
            Console.WriteLine("║      PROYECTO: LISTAS ENLAZADAS EN C#          ║");
            Console.WriteLine("║           2 Ejercicios Integrados              ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝\n");
            
            bool salir = false;
            
            while (!salir)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();
                
                switch (opcion)
                {
                    case "1":
                        Console.Clear();
                        EjecutarEjercicio2();
                        break;
                        
                    case "2":
                        Console.Clear();
                        EjecutarEjercicio4();
                        break;
                        
                    case "3":
                        Console.Clear();
                        MostrarInformacion();
                        break;
                        
                    case "4":
                        salir = true;
                        Console.WriteLine("\n¡Gracias por usar el programa!");
                        Console.WriteLine("Presione cualquier tecla para salir...");
                        Console.ReadKey();
                        break;
                        
                    default:
                        Console.WriteLine("Opción no válida. Intente nuevamente.");
                        break;
                }
            }
        }
        
        static void MostrarMenu()
        {
            Console.WriteLine("\n══════════════════════════════════════════");
            Console.WriteLine("MENÚ PRINCIPAL - SELECCIONE UN EJERCICIO:");
            Console.WriteLine("══════════════════════════════════════════");
            Console.WriteLine("1. Ejercicio 2: Invertir lista enlazada");
            Console.WriteLine("2. Ejercicio 4: Eliminar fuera de rango");
            Console.WriteLine("3. Información del proyecto");
            Console.WriteLine("4. Salir");
            Console.WriteLine("══════════════════════════════════════════");
            Console.Write("Seleccione (1-4): ");
        }
        
        static void EjecutarEjercicio2()
        {
            Console.WriteLine("╔════════════════════════════════════════════════╗");
            Console.WriteLine("║           EJERCICIO 2: INVERTIR LISTA          ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝\n");
            
            // Versión simplificada para demostración
            Console.WriteLine("DEMOSTRACIÓN DEL ALGORITMO:\n");
            
            Console.WriteLine("Algoritmo para invertir lista:");
            Console.WriteLine("1. Inicializar: anterior = null, actual = cabeza");
            Console.WriteLine("2. Mientras actual != null:");
            Console.WriteLine("   2.1 siguiente = actual.Siguiente");
            Console.WriteLine("   2.2 actual.Siguiente = anterior");
            Console.WriteLine("   2.3 anterior = actual");
            Console.WriteLine("   2.4 actual = siguiente");
            Console.WriteLine("3. cabeza = anterior");
            
            Console.WriteLine("\nEjemplo práctico:");
            Console.WriteLine("Lista original: 10 -> 20 -> 30 -> 40 -> null");
            Console.WriteLine("Lista invertida: 40 -> 30 -> 20 -> 10 -> null");
            
            Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
            Console.ReadKey();
            Console.Clear();
        }
        
        static void EjecutarEjercicio4()
        {
            Console.WriteLine("╔════════════════════════════════════════════════╗");
            Console.WriteLine("║    EJERCICIO 4: ELIMINAR FUERA DE RANGO        ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝\n");
            
            Console.WriteLine("DEMOSTRACIÓN DEL ALGORITMO:\n");
            
            Console.WriteLine("Algoritmo para eliminar fuera de rango [min, max]:");
            Console.WriteLine("1. Eliminar del inicio mientras esté fuera de rango");
            Console.WriteLine("2. Recorrer lista y eliminar nodos en medio:");
            Console.WriteLine("   Si nodo.Siguiente está fuera de rango:");
            Console.WriteLine("     nodo.Siguiente = nodo.Siguiente.Siguiente");
            
            Console.WriteLine("\nEjemplo práctico:");
            Console.WriteLine("Lista original: 15, 25, 35, 45, 55, 65, 75");
            Console.WriteLine("Rango: [30, 60]");
            Console.WriteLine("Resultado: 35, 45, 55");
            
            Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
            Console.ReadKey();
            Console.Clear();
        }
        
        static void MostrarInformacion()
        {
            Console.WriteLine("╔════════════════════════════════════════════════╗");
            Console.WriteLine("║          INFORMACIÓN DEL PROYECTO             ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝\n");
            
            Console.WriteLine("ESTRUCTURA DEL PROYECTO:");
            Console.WriteLine("├── Program.cs          (Menú principal)");
            Console.WriteLine("├── Nodo.cs             (Clase Nodo)");
            Console.WriteLine("├── ListaEnlazada.cs    (Clase base)");
            Console.WriteLine("├── Ejercicio2_Invertir.cs");
            Console.WriteLine("└── Ejercicio4_Rango.cs");
            
            Console.WriteLine("\nAUTOR: [Tu Nombre]");
            Console.WriteLine("ASIGNATURA: Fundamentos de Sistemas Digitales");
            Console.WriteLine("DOCENTE: Ing. Juan Carlos Viera Velasco, Msc.");
            Console.WriteLine("\nPresione cualquier tecla para volver...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}