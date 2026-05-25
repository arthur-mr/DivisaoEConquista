namespace DivisaoEConquista;

using System;

public class Questao4
{
    public static int? EncontrarMaioria(int[] A, int inicio, int fim)
    {
        if (inicio == fim)
            return A[inicio];

        int meio = inicio + (fim - inicio) / 2;
        int? maioriaEsquerda = EncontrarMaioria(A, inicio, meio);
        int? maioriaDireita = EncontrarMaioria(A, meio + 1, fim);

        if (maioriaEsquerda == maioriaDireita)
            return maioriaEsquerda;

        int contagemEsquerda = ContarOcorrencias(A, maioriaEsquerda, inicio, fim);
        int contagemDireita = ContarOcorrencias(A, maioriaDireita, inicio, fim);

        int tamanhoSubvetor = fim - inicio + 1;

        if (contagemEsquerda > tamanhoSubvetor / 2)
            return maioriaEsquerda;

        if (contagemDireita > tamanhoSubvetor / 2)
            return maioriaDireita;

        return null;
    }

    private static int ContarOcorrencias(int[] A, int? valor, int inicio, int fim)
    {
        if (valor == null) return 0;

        int contagem = 0;
        for (int i = inicio; i <= fim; i++)
        {
            if (A[i] == valor)
                contagem++;
        }
        return contagem;
    }

    public static void Testar()
    {
        int[] vetor = { 1, 2, 1, 1, 3 };
        int? resultado = EncontrarMaioria(vetor, 0, vetor.Length - 1);
        Console.WriteLine($"Q4 - Valor maioria: {resultado}");
    }
}