namespace Teste_Calculadora;

public class ImcCalculatorService
{
    public string ObterClassificacao(double imc) => imc switch
    {
        < 18.5 => "Abaixo do peso",
        < 25.0 => "Peso normal",
        < 30.0 => "Sobrepeso",
        < 35.0 => "Obesidade Grau I",
        < 40.0 => "Obesidade Grau II",
        _       => "Obesidade Grau III"
    };
}
