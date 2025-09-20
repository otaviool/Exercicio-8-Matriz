using System;
using MinhaBiblioteca;

class Program
{
    static int ContarRaiosMesmoLocal(int[,] matriz)
    {
        int cont = 0;
        for (int i = 0; i < matriz.GetLength(0); i++)
        {
            for (int j = 0; j < matriz.GetLength(1); j++)
            {
                if (matriz[i, j] > 1)
                {
                    cont++;
                }
            }
        }
        return 0;

    }
    static void Main()

    {
        int x, y, quantRaios;
        int linhas, cols;
        Console.Write("Quatidade de linhas e colunas: ");
        linhas = int.Parse(Console.ReadLine());
        cols = int.Parse(Console.ReadLine());
        int [,]mapa = new int[linhas, cols];
       Console.Write("Quantos raios foram anotados: ");
       quantRaios = int.Parse(Console.ReadLine());
       for (int i = 0; i < quantRaios; i++)
       {
           Console.WriteLine("Coordenada que o raio caiu :");
           x = int.Parse(Console.ReadLine());
           y = int.Parse(Console.ReadLine());
           mapa[x, y]++;

       }


    }
}