namespace DesafioPrático1Ex4;


class Program
{
    static void Main()
    {
        Console.WriteLine($"Digite sua frase: ");
        string frase = Console.ReadLine();

        string noWhiteSpace = frase.Replace(" ", "");

        Console.WriteLine($"O número de letras dessa plavra/frase é: {noWhiteSpace.Length}");

        Console.WriteLine($"O número de letras dessa plavra/frase é (contando os espaços): {frase.Count()}");
    }
}