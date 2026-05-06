
namespace LanchoneteCsharp
{
    public class lanche : produto
    {
        private decimal taxaEmbalagem = 2.00m;

        public lanche(string nomeProduto, decimal precoBase) : base(nomeProduto, precoBase)
        {

        }

        public override decimal CalcularPrecoFinal()
        {
            return precoBase + taxaEmbalagem;
        }

        public override void ExibirResumo()
        {
            Console.WriteLine($"Tipo: Lanche");
            base.ExibirResumo();
            Console.WriteLine();
        }
    }
}