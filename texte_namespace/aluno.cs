using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace alunosSenai
{
    public class aluno
    {
        public string nome;
        public int idade;

        public void ExibirAluno()
        {
            Console.WriteLine($"Nome: {nome} - Idade: {idade}");
            
        }
    }
}
