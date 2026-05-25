namespace DivisaoEConquista;

using System;

public class Questao3
{
    public static string InverterString(string s)
    {
        if (s.Length <= 1)
            return s;

        int meio = s.Length / 2;
        string esquerda = s.Substring(0, meio);
        string direita = s.Substring(meio);

        return InverterString(direita) + InverterString(esquerda);
    }

    public static void Testar()
    {
        string resultado = InverterString("FURB");
        Console.WriteLine($"Q3 - String invertida: {resultado}");
    }
}
