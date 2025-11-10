namespace DesafioPrático1Ex1;


class Program
{
    static void Main()
    {
        Console.WriteLine($"Digite seu nome: ");
        string nome = Console.ReadLine();

        Console.WriteLine("Digite sua mensagem de boas-vindas: ");
        string mensagem = Console.ReadLine();


        Console.WriteLine($"Olá {nome}!, {mensagem}");
    }
}