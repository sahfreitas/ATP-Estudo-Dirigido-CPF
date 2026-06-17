using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Digite a quantidade de CPFs: ");
        int quantidade = int.Parse(Console.ReadLine());

        GravaArquivo(quantidade);

        Console.WriteLine("CPFs gerados com sucesso!");
    }

    static void GravaArquivo(int quantidade)
    {
        StreamWriter sw = null;

        try
        {
            sw = File.AppendText("exemplo.txt");

            for (int i = 0; i < quantidade; i++)
            {
                string cpf = GerarCPF();
                sw.WriteLine(cpf);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro ao gravar arquivo: " + ex.Message);
        }
        finally
        {
            if (sw != null)
                sw.Close();
        }
    }

    static string GerarCPF()
    {
        Random random = new Random();

        int[] cpf = new int[11];

        for (int i = 0; i < 9; i++)
            cpf[i] = random.Next(0, 10);

        int soma = 0;
        for (int i = 0; i < 9; i++)
            soma += cpf[i] * (10 - i);

        int resto = (soma * 10) % 11;
        cpf[9] = (resto == 10) ? 0 : resto;

        soma = 0;
        for (int i = 0; i < 10; i++)
            soma += cpf[i] * (11 - i);

        resto = (soma * 10) % 11;
        cpf[10] = (resto == 10) ? 0 : resto;

        return $"{cpf[0]}{cpf[1]}{cpf[2]}.{cpf[3]}{cpf[4]}{cpf[5]}.{cpf[6]}{cpf[7]}{cpf[8]}-{cpf[9]}{cpf[10]}";
    }
}