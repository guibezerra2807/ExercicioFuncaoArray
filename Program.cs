namespace LanchoneteCsharp.models;

class Program
{
    static void Main(string[] args)
    {
        List<produto> pedido = new List<produto>();

        pedido.Add(new lanche("X-Salada", 26.00m));
        pedido.Add(new bebida("Coca-Cola", 8.00m));
        pedido.Add(new sobremesa("Brigadeiro", 16.00m));

        Console.WriteLine($"======RESUMO PEDIDO======");

        decimal Total = 0;

        foreach(produto produto in pedido)
        {
            produto.ExibirResumo();
            Total += produto.CalcularPrecoFinal();
        }

        Console.WriteLine($"Total do pedido: R$: {Total:f2}");
        
        
    }
}
