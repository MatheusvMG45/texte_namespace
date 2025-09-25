using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

using motoSenai;
using carroSenai;

namespace atividade_Namespace
{
    internal class Program
    {
        static void Main(string[] args)
        {
            moto moto1 = new moto();
            carro carro1 = new carro();
            moto1.ano = 2020;
            moto1.marca = "Honda";
            moto1.preco = 15000.00;
            carro1.anoC = 2018;
            carro1.marcaC = "Ford";
            carro1.precoC = 40000.00;
            moto1.Moto();
            carro1.Carro();
            Console.ReadKey();
        }
        
    }
}
