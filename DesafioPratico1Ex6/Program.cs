namespace DesafioPratico1Ex5;

class Program
{
    static void Main()
    {
        Console.WriteLine("Selecione o formato de data desejado (Pressione o número desejado)");

        while (true)
        {
            Console.WriteLine("1. Formato Completo");
            Console.WriteLine("2. Formato dd/mm/yyyy");
            Console.WriteLine("3. Apenas a hora");
            Console.WriteLine("4. Mês por extenso");
            Console.WriteLine("Qualquer Tecla para sair");
            Console.WriteLine();


            ConsoleKeyInfo key = Console.ReadKey();
            Console.WriteLine();
            DateTime dataHoraAtual = DateTime.Now;

            switch (key.Key)
            {
                case ConsoleKey.D1:
                    string dataCompleta = dataHoraAtual.ToString("dddd dd/MM/yyyy HH:mm:ss");
                    Console.WriteLine($"Formato Completo: {dataCompleta}");
                    Console.WriteLine();
                    break;
                case ConsoleKey.D2:
                    string dataFormatted = dataHoraAtual.ToString("dd/MM/yyyy");
                    Console.WriteLine($"Formato Data: {dataFormatted}");
                    Console.WriteLine();
                    break;
                case ConsoleKey.D3:
                    string timeFormatted = dataHoraAtual.ToString("HH:mm:ss");
                    Console.WriteLine($"Formato Hora: {timeFormatted}");
                    Console.WriteLine();
                    break;
                case ConsoleKey.D4:
                    string extensoFormatted = dataHoraAtual.ToString("dd MMMM yyyy");
                    Console.WriteLine($"Formato mês por extenso: {extensoFormatted}");
                    Console.WriteLine();
                    break;
                default:
                    return;
            }
        }
    }
}