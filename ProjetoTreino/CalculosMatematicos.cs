namespace ProjetoTreino
{
    internal class CalculosMatematicos
    {
        public (int resultadoDaAdicao, string autor) Adicao(int valor1, int valor2)
        {
            int resultado = valor1 + valor2;
            return (resultado, "Leonardo");
        }
    }
}
