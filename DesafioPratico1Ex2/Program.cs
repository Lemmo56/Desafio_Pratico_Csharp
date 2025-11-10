namespace DesafioPrático1Ex2;


class Program
{
    static void Main()
    {
        //Console.WriteLine($"Digite seu nome: ");
        //string nome = Console.ReadLine();

        //Console.WriteLine("Digite seu sobrenome ");
        //string sobreNome = Console.ReadLine();


        //Console.WriteLine($"{nome} {sobreNome}");

        Console.WriteLine($"Digite seu nome: ");
        string nome = Console.ReadLine();

        Console.WriteLine("Digite seu sobrenome ");
        string sobreNome = Console.ReadLine();

        string nomeCompleto = string.Join(" ", [nome, sobreNome]);

        Console.WriteLine($"{nomeCompleto}");
    }
}