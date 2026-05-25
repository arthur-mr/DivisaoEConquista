namespace DivisaoEConquista;

using System;

public class Questao2
{
    public static int EncontrarIndiceMagico(int[] A, int inicio, int fim)
    {
        if (inicio > fim)
            return -1;

        int meio = inicio + (fim - inicio) / 2;
        int valorMeio = A[meio];

        if (valorMeio == meio)
            return meio;

        int indiceFimEsquerda = Math.Min(meio - 1, valorMeio);
        int esquerda = EncontrarIndiceMagico(A, inicio, indiceFimEsquerda);
        if (esquerda >= 0)
            return esquerda;

        int indiceInicioDireita = Math.Max(meio + 1, valorMeio);
        int direita = EncontrarIndiceMagico(A, indiceInicioDireita, fim);
        return direita;
    }

    public static void Testar()
    {
        int[] vetor = { -1, -1, 1, 3, 8, 9 };
        int indice = EncontrarIndiceMagico(vetor, 0, vetor.Length - 1);
        Console.WriteLine($"Q2 - Valor encontrado: {indice}");
    }
}
