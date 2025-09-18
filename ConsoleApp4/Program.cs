using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Diretor diretor = new Diretor();
            diretor.nome = "Ronaldo";
            diretor.tempodegestao = 8;
            Escola escola = new Escola();
            escola.diretor = diretor;
            escola.nomeescola = "SESI";
            escola.Exibir();
        }
        public class Diretor
        {
            public string nome;
            public int tempodegestao;
        }
        public class Escola
        {
            public string nomeescola;
            public Diretor diretor;

            public void Exibir()
            {
                Console.WriteLine($"Nome escola: {nomeescola}, Nome Diretor : {diretor.nome}, Tempo de gestão: {diretor.tempodegestao} horas.");
            }
        }
    }
    
}
