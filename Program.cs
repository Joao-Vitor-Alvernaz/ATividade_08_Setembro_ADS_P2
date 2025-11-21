using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_08_setembro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int op = 0;

            do
            {
                
                op = Menu();
                Console.Clear();
                switch (op)
                {
                    case 1:
                        Vetor_Inteiros();
                        break;
                    case 2:
                        Soma_Vetores();
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                    case 5:
                        break;
                    case 6:
                        break;
                    case 7:
                        break;
                }
                Console.Clear();
            } while (op != 0);
        }

        public static int Menu()
        {
            int op;
            Console.WriteLine("-----MENU-----\n");
            Console.WriteLine("1 - Criando um vetor de inteiros");
            Console.WriteLine("2 - Soma de elementos do vetor");
            Console.WriteLine("3 - Maior e menor valor");
            Console.WriteLine("4 - Média de valores");
            Console.WriteLine("5 - Elementos pares e ímpares");
            Console.WriteLine("6 - Invertendo a ordem dos elementos");
            Console.WriteLine("7 - ");
            op = Convert.ToInt32(Console.ReadLine());
            return op;
        }

        public static void Vetor_Inteiros()
        {
            int[] numeros = new int[5];

            for(int i = 0; i < 5; i++)
            {
                Console.Write($"Informe qual o {i+1}º número: ");
                numeros[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("\nVETOR PREENCHIDO\n");
            for(int i = 0;i < 5; i++)
            {
                Console.WriteLine($"O {i+1}º número é {numeros[i]}");
            }
            Console.WriteLine("\nPRESSIONE ENTER PARA CONTINUAR");
            Console.ReadLine();
        } 

        public static void Soma_Vetores()
        {
            int[] numeros = new int[10];
            int soma = 0;

            for( int i = 0; i <10; i++)
            {
                Console.Write($"Digite o {i+1}º número:");
                numeros[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("\nVETOR PREENCHIDO\n");
            for(int i = 0; i < 10; i++)
            {
                soma = soma + numeros[i];
            }
            Console.WriteLine($"A soma de todos os valores é {soma}");

            Console.WriteLine("\nPRESSIONE ENTER PARA CONTINUAR\n");
            Console.ReadLine();
        }
    }
}
