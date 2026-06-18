using Teste_Calculadora;

Console.WriteLine("Calculadora Simples");
Console.WriteLine("Opção 1 - Somar");
Console.WriteLine("Opção 2 - Subtrair");
Console.WriteLine("Opção 3 - Multiplicar");
Console.WriteLine("Opção 4 - Dividir");
Console.WriteLine("Escolha uma opção: ");
int opcao = int.Parse(Console.ReadLine());

Console.Write("Informe o primeiro número: ");
double num1 = double.Parse(Console.ReadLine());
Console.Write("Informe o segundo número: ");
double num2 = double.Parse(Console.ReadLine());

double resultado;

Calcular calc = new Calcular();

switch (opcao)

{
    case 1:
        resultado = calc.Somar(num1, num2);
        Console.WriteLine($"O resultado é: {resultado}");
        break;
    case 2:
        resultado = calc.Subtrair(num1, num2);
        Console.WriteLine($"O resultado é: {resultado}");
        break;
    case 3:
        resultado = calc.Multiplicar(num1, num2);
        Console.WriteLine($"O resultado é: {resultado}");
        break;
    case 4:
        resultado = calc.Dividir(num1, num2);
        Console.WriteLine($"O resultado é: {resultado}");
        break;
default:
        Console.WriteLine("Opção inválida...");
        break;
}
