using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace motoSenai
{
    public class moto
    {
        public int ano;
        public string marca;
        public double preco;

        public void Moto()
        {
            Console.WriteLine($"Ano da moto {ano}, marca {marca}, preço {preco}");
        }
    }
}
