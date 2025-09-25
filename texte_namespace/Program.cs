using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using alunosSenai;
using escolaSenai;
using professorSenai;

namespace senai
{
    class Program
    {
        static void Main(string[] args)
        {
            professor prof = new professor();
            prof.nome = "Ana";
            prof.idade = 30;
            prof.materia = "Matemática";
            prof.ExibirProfessor();

            aluno al = new aluno();
            al.nome = "Ronaldo";
            al.idade = 35;
            al.ExibirAluno();


            escola esc = new escola();
            esc.cidade = "São Paulo";
            esc.numero = 592;
            esc.ExibirEscola();     




        }
    }
}
