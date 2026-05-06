namespace LanchoneteCsharp
{
    public abstract class produto
    {

        // Get -> Utilizado para dados que podem apenas ser observados
        // Set -> Utilizado quando um dado pode ser alterado SETADO
       private decimal precoBaseProduto;
       public string nomeProduto {get;set;}
       public decimal precoBase
       {
         get {return precoBaseProduto;}
         set 
         {
            if(value>=0)
            {
                precoBaseProduto = value;
            }
            else
            {
                precoBaseProduto = 0;
            }
         }
       
       }

        // Construtor
       public produto(string nome, decimal precoBase)
       {
            nomeProduto = nome;
            precoBaseProduto = precoBase;
       }


        // Método abstrato
       public abstract decimal CalcularPrecoFinal();

       public virtual void ExibirResumo()
    
       {
        Console.WriteLine($"Produto: {nomeProduto}");
        Console.WriteLine($"Preço final: {CalcularPrecoFinal():f2}");
       }
    }
}