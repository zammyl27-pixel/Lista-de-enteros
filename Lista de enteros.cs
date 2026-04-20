using System;
using System.Collections.Generic;

class Program
{
    static List<int> lista = new List<int>();

    static void Main()
    {
        // a) Leer enteros hasta -9999
        Console.WriteLine("Ingrese enteros positivos (-9999 para terminar):");
        int num;
        do
        {
            num = int.Parse(Console.ReadLine());
            if (num != -9999 && num > 0)
            {  // Validar positivo
                lista.Add(num);
            }
        } while (num != -9999);

        // Verificar si lista está vacía
        if (lista.Count == 0)
        {
            Console.WriteLine("No se ingresaron números.");
            return;
        }

        // b) Imprimir lista completa
        Console.WriteLine("\nLista completa:");
        foreach (int n in lista)
        {
            Console.Write(n + " ");
        }
        Console.WriteLine();

        // c) Imprimir impares
        odd_print();

        // d) y f) Máximo y su posición
        int max = find_max();
        int pos = find_pos(max);
        Console.WriteLine($"\nEl valor máximo es {max} en la posición {pos}");
    }

    // c) Función para imprimir impares
    static void odd_print()
    {
        Console.Write("Números impares: ");
        bool hayImpares = false;
        foreach (int n in lista)
        {
            if (n % 2 != 0)
            {
                Console.Write(n + " ");
                hayImpares = true;
            }
        }
        if (!hayImpares) Console.Write("Ninguno");
        Console.WriteLine();
    }

    // d) Función para encontrar máximo - CORREGIDA
    static int find_max()
    {
        if (lista.Count == 0) return 0;

        int max = lista[0];
        for (int i = 1; i < lista.Count; i++)
        {  // Empezar desde i=1
            if (lista[i] > max)
            {
                max = lista[i];
            }
        }
        return max;
    }

    // e) Función para encontrar posición
    static int find_pos(int x)
    {
        for (int i = 0; i < lista.Count; i++)
        {
            if (lista[i] == x)
            {
                return i;
            }
        }
        return -1; // No encontrado
    }
}