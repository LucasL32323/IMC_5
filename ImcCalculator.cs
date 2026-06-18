namespace Teste_Calculadora;

public class ImcResultado
{
    public double Imc { get; set; }
}

public class ImcCalculator
{
    public ImcResultado CalcularImc(double peso, double altura)
    {
        double imc = peso / (altura * altura);
        return new ImcResultado { Imc = Math.Round(imc, 2) };
    }
}
