int opcao, temp;
double res;

Console.WriteLine("Olá, este é um conversor de temperatura! Realizará a conversão de Celsius para Fahrenheit!");
Console.WriteLine("Escolha qual será a escala termométrica base para converter para a oposta!");
Console.WriteLine("1-Celsius\n2-Fahrenheit");
opcao = int.Parse(Console.ReadLine());
Console.WriteLine("Escreva o número da temperatura:");
temp = int.Parse(Console.ReadLine());

switch (opcao)
{
    case 1:
        res = temp * 9.0 / 5 + 32;
        Console.WriteLine($"Sua temperatura em Fahremheit: {res}");
        break;

    case 2:
        res = (temp - 32) * 5.0 / 9;

        Console.WriteLine($"Sua temperatura em Celsius é: {res}");
        break;

    default:
        Console.WriteLine("Insira uma opção válida!");
        break;

}





