using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LanchoneteCsharp
{
    public class sobremesa : produto
    {
        public override void ExibirResumo()
        {
            Console.WriteLine($"Tipo: Sobremesa");
            base.ExibirResumo();
            Console.WriteLine($"Desconto: {AplicarDesconto():f2}");
            Console.WriteLine();
            
        }

        public override decimal CalcularPrecoFinal() 
        {
           return precoBase - AplicarDesconto();
        }

        public sobremesa(string nomeProduto, decimal precoBase) : base(nomeProduto, precoBase)
        {}

        public decimal AplicarDesconto()
        {
            return precoBase * 0.10m;
        }
    }
}