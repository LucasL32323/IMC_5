using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Teste_Calculadora
{
    public class Calcular
    {
        public double Resultado {get; set;}

        public double Somar(double num1, double num2)
        {
            Resultado = num1 + num2;
            return Resultado;
        }

        public double Subtrair(double num1, double num2)
        {
            Resultado = num1 - num2;
            return Resultado;
        }

        public double Multiplicar(double num1, double num2)
        {
            Resultado = num1 * num2;
            return Resultado;
        }

        public double Dividir(double num1, double num2)
        {
            Resultado = num1 / num2;
            return Resultado;
        }
        }
}