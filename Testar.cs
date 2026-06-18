using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Teste_Calculadora
{
    public class Testar_Soma
    {
        private readonly Calcular calc = new Calcular();
        [Fact]
        public void Testar_Som()
        {
            double resultado = calc.Somar(9, 8);
            Assert.Equal(17, resultado);
        }
    }
public class Testar_Sub
    {
        private readonly Calcular call = new Calcular();
        [Fact]
        public void Testar_Subtrair()
        {
            double resultado = call.Subtrair(9, 8);
            Assert.Equal(1, resultado);
        }
    }
        public class Testar_Mult
        {
        
        private readonly Calcular call = new Calcular();
        [Fact]
        public void Testar_Multiplicar()
        {
            double resultado = call.Multiplicar(9, 8);
            Assert.Equal(72, resultado);
        }

        public class Testar_Div
        {
        private readonly Calcular call = new Calcular();
        [Fact]
        public void Testar_Dividir()
        {
            double resultado = call.Dividir(9, 8);
            Assert.Equal(1.125, resultado);
        }
        
    }
}
}