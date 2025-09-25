using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using escolaSenai;
using alunosSenai;

namespace professorSenai
{
    public class professor : escola
    {
        public string nome;
        public int idade;
        public string materia;
        public aluno alu;

        public void ExibirProfessor()
        {
            Console.WriteLine($"Nome: {nome} - Idade: {idade} - Matéria: {materia}");
        }
    }
}
