using System.Text.RegularExpressions;

namespace DesafioPratico1Ex5;
class Program
{
    static void Main()
    {
        Console.WriteLine("Digite sua placa: ");
        string placa = Console.ReadLine();
        string letras = placa.Substring(0, 2);
        string numeros = placa.Substring(3, 3);

        bool somenteLetras = Regex.IsMatch(letras, "^[a-zA-Z]+$");
        bool somenteNum = Regex.IsMatch(numeros, "^\\d+$");

        if (somenteLetras && somenteNum)
        {
            Console.WriteLine("Verdadeiro");
        }
        else
        {
            Console.WriteLine("Falso");
        }

    }
}