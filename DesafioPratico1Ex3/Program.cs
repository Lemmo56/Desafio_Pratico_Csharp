namespace DesafioPrático1Ex3;


class Program
{
    static void Main()
    {
        Console.WriteLine("Digite o primeiro Número:");
        string step1 = Console.ReadLine();
        double num1 = double.Parse(step1);

        Console.WriteLine("Digite o segundo Número:");
        string step2 = Console.ReadLine();
        double num2 = double.Parse(step2);

        Soma(num1, num2);
        Subtracao(num1, num2);
        Multiplicacao(num1, num2);
        Divisao(num1, num2);
        Media(num1, num2);
    }

    static void Soma(double num1, double num2)
    {
        double result = num1 + num2;
        Console.WriteLine($"A soma dos números é: {result}");
    }

    static void Subtracao(double num1, double num2)
    {
        double result = num1 - num2;
        Console.WriteLine($"A subtração dos números é: {result}");
    }

    static void Multiplicacao(double num1, double num2)
    {
        double result = num1 * num2;
        Console.WriteLine($"A multiplicação dos números é: {result}");
    }

    static void Divisao(double num1, double num2)
    {
        if (num2 != 0)
        {
            double result = num1 / num2;
            Console.WriteLine($"A divisão dos números é: {result}");
        }
        else
        {
            Console.WriteLine("Não é possível realizar uma divisão por zero");
        }

    }

    static void Media(double num1, double num2)
    {
        double result = (num1 + num2) / 2;
        Console.WriteLine($"A média dos dois números é: {result}");
    }
}