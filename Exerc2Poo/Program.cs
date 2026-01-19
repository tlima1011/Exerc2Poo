using System;
using System.Globalization; 

namespace Exerc2Poo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Funcionario f = new Funcionario(); 

            Console.WriteLine("Informe dados do funcionário: ");
            Console.Write("Nome: ");
            f.Nome = Console.ReadLine(); 

            Console.Write("Salário Bruto: ");
            f.SalarioBruto = double.Parse(Console.ReadLine(),CultureInfo.InvariantCulture);

            Console.Write("Imposto: ");
            f.Imposto = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            
            Console.WriteLine("\nFuncionário: " + f);
            Console.Write("\nDigite a porcentagem para aumentar o salário: ");

            double porcentagemAumento = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            f.AumentarSalario(porcentagemAumento);

            Console.WriteLine("\nDados Atualizados: " +f);


        }
    }
}