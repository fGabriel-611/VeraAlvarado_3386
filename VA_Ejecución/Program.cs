using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VA_Clases;

namespace VA_Ejecución
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Grafo g = new Grafo();
            g.generar_costos();
            int opcion = 0;
            do
            {
                Console.WriteLine("\n========== MENU ==========");
                Console.WriteLine("1. Ver matriz de conexiones");
                Console.WriteLine("2. Ver costos del recorrido");
                Console.WriteLine("3. Elegir inicio y final (Mejor ruta)");
                Console.WriteLine("4. Salir");
                Console.Write("Elige una opción: ");
                string texto = Console.ReadLine();
                opcion = int.Parse(texto);
                switch (opcion)
                {
                    case 1:
                        g.mostrar_matriz();
                        Console.WriteLine("\nPresiona una tecla para continuar...");
                        Console.ReadKey();
                        Console.Clear();
                        break; 
                    case 2:
                        g.mostrar_costos();
                        break;
                    case 3:
                        Console.WriteLine("\n--- LUGARES DISPONIBLES ---");
                        for (int i = 0; i < g.nombres.Length; i++) Console.WriteLine($"{i + 1}. {g.nombres[i]}");
                        int origen, destino;
                        Console.Write("\nElige punto de origen: ");
                        string textoOrigen = Console.ReadLine();   // Leer lo que escribió el usuario
                        origen = Convert.ToInt32(textoOrigen);     // Convertirlo a número
                        Console.Write("Elige punto de destino: ");
                        string textoDestino = Console.ReadLine();   // Leer lo que escribió el usuario
                        destino = Convert.ToInt32(textoDestino);     // Convertirlo a número
                        g.dijkstra(origen - 1, destino - 1);
                        break;
                    case 4:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            } while (opcion != 4);
        }
    }
}
