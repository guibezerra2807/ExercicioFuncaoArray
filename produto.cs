namespace LanchoneteCsharp
{
    public abstract class produto
    {

        // Get -> Utilizado para dados que podem apenas ser observados
        // Set -> Utilizado quando um dado pode ser alterado SETADO
       public string nome {get;set;}
       public decimal precoBase {get;set;}


       public abstract void CalcularPrecoFinal();

       public void ExibirResumo()
       {
        Console.WriteLine($"Produto: {nome}");
        Console.WriteLine($"Preço final: ");
        
        
       }
    }
}