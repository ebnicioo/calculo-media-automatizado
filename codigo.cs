using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {


        static void Main(string[] args)

        {
            int alunos, avaliacoes;
            Console.Write("quantos alunos fizeram as provas: ");
            alunos = Convert.ToInt32(Console.ReadLine());
            Console.Write("qual a quantidade de provas: ");
            avaliacoes = Convert.ToInt32(Console.ReadLine());
            double[,] notas = new double[alunos, avaliacoes];
            double[] medias = new double[alunos];
            for (int l = 0; l < alunos; l++)
            {
                for (int c = 0; c < avaliacoes; c++)
                {
                    Console.Write("qual a nota do aluno " + (l + 1) + " na prova " + (c + 1) + ": ");
                    notas[l, c] = Convert.ToDouble(Console.ReadLine());
                }
            }
            for (int l = 0; l < alunos; l++)
            {
                double soma = 0;
                for (int c = 0; c < avaliacoes; c++)
                {
                    soma += notas[l, c];
                }
                medias[l] = soma / avaliacoes;
            }
            for (int l = 0; l < alunos; l++)
            {
                Console.WriteLine("Aluno " + (l + 1) + " - Média: " + medias[l]);
            }
            Console.ReadKey();
        }
    }
}