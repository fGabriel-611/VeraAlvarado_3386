using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VA_Clases
{
    public class Grafo
    {
        public string[] nombres = { "Casa", "Plazuela", "Verdulería", "Carne", "Fruta" };
        public int[,] ma = new int[,]
        {
            { 0,1,0,0,1},
            { 1,0,1,1,0},
            { 0,1,0,1,1},
            { 0,1,1,0,1},
            { 1,0,1,1,0}
        };
        public int[,] costos = new int[5, 5];
        Random r = new Random();
        public void generar_costos()
        {
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (ma[i, j] == 1) costos[i, j] = r.Next(5, 21);
                    else costos[i, j] = 0;
                }
            }
        }
        public void mostrar_matriz()
        {
            Console.WriteLine("\n--- MATRIZ DE CONEXIONES ---");
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                    Console.Write(ma[i, j] + "  ");
                Console.WriteLine();
            }
        }
        public void mostrar_costos()
        {
            Console.WriteLine("\n--- COSTOS DEL GRAFO ---\n");
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (costos[i, j] > 0)
                        Console.WriteLine($"{nombres[i]} -> {nombres[j]} : S/. {costos[i, j]}");
                }
            }
        }
        public void dijkstra(int inicio, int fin)
        {
            int n = nombres.Length;
            int[] dist = new int[n];
            bool[] visitado = new bool[n];
            int[] anterior = new int[n];

            for (int i = 0; i < n; i++)
            {
                dist[i] = int.MaxValue;
                visitado[i] = false;
                anterior[i] = -1;
            }
            dist[inicio] = 0;
            for (int k = 0; k < n; k++)
            {
                int actual = -1;
                for (int i = 0; i < n; i++)
                {
                    if (visitado[i] == false)
                    {
                        if (actual == -1 || dist[i] < dist[actual])
                        {
                            actual = i;
                        }
                    }
                }
                visitado[actual] = true;
                for (int vec = 0; vec < n; vec++)
                {
                    if (ma[actual, vec] == 1)
                    {
                        int nuevoCosto = dist[actual] + costos[actual, vec];
                        if (nuevoCosto < dist[vec])
                        {
                            dist[vec] = nuevoCosto;
                            anterior[vec] = actual;
                        }
                    }
                }
            }
            Console.WriteLine($"\n--- MEJOR RUTA DESDE {nombres[inicio]} HASTA {nombres[fin]} ---");
            string ruta = "";
            int temp = fin;
            while (temp != -1)
            {
                ruta = nombres[temp] + " -> " + ruta;
                temp = anterior[temp];
            }
            Console.WriteLine(ruta);
            Console.WriteLine("Costo total: S/. " + dist[fin]);
        }
    }
}
