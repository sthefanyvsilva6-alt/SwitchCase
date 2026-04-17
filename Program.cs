double n1, n2, resultado;
string operacao;

Console.Write("Digite o primeiro numero: ");
n1 = double.Parse(Console.ReadLine());

Console.Write("Digite o segundo numero: ");
n2 = double.Parse(Console.ReadLine());

Console.WriteLine(" Escolha a operacao  1= +, 2= -, 3= *, 4= / ");
operacao = Console.ReadLine();

switch (operacao)
{
    case "1":
    resultado = n1 + n2;
    Console.WriteLine($"resultado: {resultado}");
    break;

    case "2":
    resultado = n1 - n2;
    Console.WriteLine($"resultado: {resultado}");
    break;

    case "3":
    resultado = n1 * n2;
    Console.WriteLine($"resultado: {resultado}");
    break;

    case "4":
    resultado = n1 / n2;
    Console.WriteLine($"resultado: {resultado}");
    break;

    default:
    Console.WriteLine("Operacao invalida. ");
    break;
}
Console.WriteLine("\n pressione qualquer tecla.");
Console.ReadKey();