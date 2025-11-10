namespace ProjetoTreino
{
    public class Carro
    {
        public string Modelo { get; set; }
        public Cor cor { get; set; }


        public void PrintNomeCarro() => Console.WriteLine(Modelo);
    }
}
