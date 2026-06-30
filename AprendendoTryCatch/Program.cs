using System;

namespace AprendendoTryCatch;

internal class Program
{
    static void Main(string[] args)
    {
       try
        {
            Console.WriteLine("Digite o primeiro número:");
            int numero1 = int.Parse(Console.ReadLine()!); 
            Console.WriteLine("Digite o primeiro número:");
            int numero2 = int.Parse(Console.ReadLine()!);

            int resultado = numero1 / numero2;
            Console.WriteLine($"A divisão é {resultado}");
        }
        catch(Exception ex)
        {
            Console.WriteLine("Ocorreu um erro ao converter o texto para número");
            Console.WriteLine($"Erro: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Programa encerrado.");
        }
    }
}

