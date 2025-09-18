using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Funcionario funcionario = new Funcionario();
            funcionario.nome = "Ronaldo";
            funcionario.cargo = "Caminhoneiro";
            Empresa empresa = new Empresa();
            empresa.funcionario = funcionario;
            empresa.nomeempresa = "Jeferson caminhões";
            empresa.Exibir();
        }
        public class Funcionario
        {
            public string nome;
            public string cargo;
        }
        public class Empresa
        {
            public string nomeempresa;
            public Funcionario funcionario;

            public void Exibir()
            {
                Console.WriteLine($"Nome empresa: {nomeempresa}, Nome funcionario: {funcionario.nome}, Cargo: {funcionario.cargo}");
            }
        }
    }
    
}
