using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using motoSenai;

namespace carroSenai
{
   public class carro : moto
   {
      public int anoC;
      public string marcaC;
      public double precoC;

      public void Carro()
      { 
       Console.WriteLine($"Ano do carro {anoC}, marca {marcaC}, preço {precoC}");
      }
   }
    
}
