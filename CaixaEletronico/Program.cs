using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Caixa_Eletronico
{
    enum Menu { VerSaldo = 1, Depositar, Sacar, Sair }


    class Program
    {

        static void Main(string[] args)
        {
            bool escolheuSair = false;
            double saldo = 1000;

            while (!escolheuSair)
            {
                Console.WriteLine("Caixa Eletrônico");
                Console.WriteLine("Escolha uma das opções abaixo:");
                Console.WriteLine("1-Ver Saldo\n2-Depositar\n3-Sacar\n4-Sair");

                Menu opcao = (Menu)int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case Menu.VerSaldo:
                        VerSaldo(saldo);
                        break;

                    case Menu.Depositar:
                        Depositar(ref saldo);
                        break;

                    case Menu.Sacar:
                        Sacar(ref saldo);
                        break;

                    case Menu.Sair:
                        escolheuSair = true;
                        Console.WriteLine("Obrigado por usar o Caixa Eletrônico. Volte sempre!");
                        break;
                }
            }
        }

        static void VerSaldo(double saldo)
        {
            Console.WriteLine($"Saldo: R$ {saldo:C}");
        }

        static void Depositar(ref double saldo)
        {
            Console.WriteLine("Digite o valor a ser depositado:");
            double valor = double.Parse(Console.ReadLine());

            if (valor <= 0)
            {
                Console.WriteLine("Digite um valor maior que zero!");
                return;
            }

            Console.WriteLine($"Valor de {valor:C} depositado com sucesso!");

            saldo += valor;
            
        }
        static void Sacar(ref double saldo)
        {
            Console.WriteLine("Digite o valor a ser sacado:");
            double valor = double.Parse(Console.ReadLine());

            if (valor <= 0)
            {
                Console.WriteLine("Digite um valor maior que zero!");
                return;
            }

            if (valor > saldo)
            {
                Console.WriteLine("Saldo insuficiente para realizar o saque.");
            }
            else
            {
                saldo -= valor;
                Console.WriteLine($"Valor de {valor:C} sacado com sucesso!");
            }
        }
    }
}

