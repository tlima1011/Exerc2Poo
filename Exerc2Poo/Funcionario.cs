using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Exerc2Poo
{
    internal class Funcionario
    {
        public string Nome;
        public double SalarioBruto;
        public double Imposto; 

        public double SalarioLiquido()
        {
            return SalarioBruto - Imposto;
        }

        public void AumentarSalario(double p)
        {
            SalarioBruto = SalarioBruto + (SalarioBruto * p / 100.0);
        }

        public override string ToString()
        {
            return Nome + ", $" + SalarioLiquido().ToString("F2",CultureInfo.InvariantCulture);
        }




    }
}
