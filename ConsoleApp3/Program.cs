using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cliente cliente = new Cliente();
            cliente.nome = "Ronaldo";
            cliente.cpf = "123.456.789.01";
            ContaBancaria contaBancaria = new ContaBancaria();
            contaBancaria.numeroconta = 1234567890;
            contaBancaria.saldo = 250.50;
            contaBancaria.cliente = cliente;
            contaBancaria.Exibir();
        }
        public class Cliente
        {
            public string nome;
            public string cpf;
        }
        public class ContaBancaria
        {
            public int numeroconta;
            public double saldo;
            public Cliente cliente;

            public void Exibir()
            {
                Console.WriteLine($"Nome do cliente: {cliente.nome}, CPF: {cliente.cpf}, Numero da conta: {numeroconta}, Saldo: {saldo}");
            }
        }
    }
    
}
