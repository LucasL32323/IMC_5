using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Xunit;

namespace Teste_Calculadora
{
    public sealed class Test1
    {
       
       [TesteMethod]

       public void CalcularIMC()
        {
            var servico = new ImcCalculator();
            double peso = 70.0;
            double altura = 1.75;

            var resultado = servico.CalcularImc(peso, altura);

            Assert.AreEqual(22.86, resultado.Imc);

        }

        [TesteMethod]

        public void ObterClassificacao()
        {
            var servico = new ImcCalculatorService();
            double ImcTeste = 27.5;
            string classificacao = servico.ObterClassificacao(ImcTeste);
            Assert.AreEqual("Sobrepeso", classificacao);
        }

        

        
    }
}