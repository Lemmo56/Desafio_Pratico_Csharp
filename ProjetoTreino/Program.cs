namespace ProjetoTreino
{
    class Program
    {
        static void Main()
        {
            //var carro = new Carro()
            //{
            //    Modelo = "Porsche",
            //    cor = Cor.Preto
            //};

            //carro.PrintNomeCarro();
            // StartWith, EndWith, Replace, Trim, Contains, Equals

            for (int i = 0; i < 10; i++)
            {
                Teste(i);
            }

        }

        static void Teste(int num)
        {
            Console.WriteLine($"Teste {num}");

            if (num == 5)
            {
                Console.WriteLine("Teste Retornou 5");
                return;
            }

            Console.WriteLine("Teste Falhou");
        }
    }
}


