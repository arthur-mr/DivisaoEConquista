namespace DivisaoEConquista;

using System;

public class Questao1
{
    public static int BuscaBinaria(int[] A, int valor, int inicio, int fim)
    {
        if (inicio > fim)
            return -1;

        int meio = inicio + (fim - inicio) / 2;

        if (A[meio] == valor)
            return meio;

        if (A[meio] > valor)
            return BuscaBinaria(A, valor, inicio, meio - 1);

        return BuscaBinaria(A, valor, meio + 1, fim);
    }

    public static void Testar()
    {
        int[] vetor = { 1, 3, 5, 7, 9, 11 };
        int indice = BuscaBinaria(vetor, 7, 0, vetor.Length - 1);
        Console.WriteLine($"Q1 - Índice encontrado: {indice}");
    }
}