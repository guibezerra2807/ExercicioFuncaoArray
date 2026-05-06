namespace LanchoneteCsharp
{
    public class bebida : produto
    {
       public bebida(string nomeProduto, decimal precoBase) : base(nomeProduto, precoBase)
       {}

       public override decimal CalcularPrecoFinal()
       {
            return precoBase;
       }

       public override void ExibirResumo()
       {
            Console.WriteLine($"Tipo: Bebida");
            base.ExibirResumo();
            Console.WriteLine();
       }
        


    }
}