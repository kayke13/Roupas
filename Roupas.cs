using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ROUPAS
{
    internal class Program
    {
        static int contadorProd = 0;
        static int contadorVenda = 0;
        static string[,] produtos = new string[100, 4];
        static string[,] vendas = new string[100, 3];

        static void Main(string[] args)
        {
            int opcao;

            do
            {
                Console.Clear();
                opcao = Menu();
                Console.Clear();
                switch (opcao)
                {
                    case 1:
                        Cadastro();
                        break;
                    case 2:
                        Venda();
                        break;
                    case 3:
                        RelatorioVenda();
                        break;
                    case 4:
                        RelatorioFuncionario();
                        break;
                }

            } while (opcao != 0);
        }
        static int Menu()   
        {
            int opcao;

            Console.WriteLine("=========================================");
            Console.WriteLine("1 - Cadastrar produtos");
            Console.WriteLine("2 - Realizar uma venda");
            Console.WriteLine("3 - Relatório de vendas");
            Console.WriteLine("4 - Relatório de vendas por funcionários");
            Console.WriteLine("0 - Sair");
            Console.WriteLine("=========================================");
            Console.Write("Opção: ");
            opcao = int.Parse(Console.ReadLine());

            return opcao;
        }
        static void Cadastro()
        {
            Console.WriteLine("Cadastro de Produto:");
            Console.WriteLine("========================================");
            Console.WriteLine("Informe o código do Produto: ");
            string codigo = Console.ReadLine();

            if (ExisteProduto(codigo) < 0)
            {
                produtos[contadorProd, 0] = codigo;

                Console.WriteLine("Informe a descrição do Produto: ");
                produtos[contadorProd, 1] = Console.ReadLine();

                Console.WriteLine("Informe o valor do Produto: ");
                produtos[contadorProd, 2] = Console.ReadLine();

                Console.WriteLine("Informe a quantidade do Produto: ");
                produtos[contadorProd, 3] = Console.ReadLine();

                Console.WriteLine("========================================");
                Console.WriteLine("Produto cadastrado com sucesso!");
                Console.WriteLine("Clique para retornar.");
                Console.ReadKey();

                contadorProd++;
            }
            else
            {
                Console.WriteLine("Código já cadastrado! Tente novamente");
            }
        }
        static void Venda()
        {
            Console.WriteLine("Cadastro de Venda:");
            Console.WriteLine("========================================");
            Console.WriteLine("Informe o código do Produto: ");

            string codigo = Console.ReadLine();
            if (ExisteProduto(codigo) >= 0)
            {
                Console.WriteLine("Informe o codigo do Vendedor: ");
                string codigoVendedor = Console.ReadLine();

                Console.WriteLine("Informe a quantidade vendida do Produto: ");
                int quantidadeVendida = Convert.ToInt32(Console.ReadLine());

                bool atualizado = AtualizaEstoque(quantidadeVendida, ExisteProduto(codigo));

                if (atualizado)
                {
                    vendas[contadorVenda, 0] = codigo;
                    vendas[contadorVenda, 1] = codigoVendedor;
                    vendas[contadorVenda, 2] = quantidadeVendida.ToString();

                    Console.WriteLine("========================================");
                    Console.WriteLine("Venda efetuada!");
                    contadorVenda++;
                }
                else
                {
                    Console.WriteLine("========================================");
                    Console.WriteLine("Quantidade indisponivel no estoque. Venda não efetuada");
                }
            }
            else
            {
                Console.WriteLine("========================================");
                Console.WriteLine("Codigo não encontrado!");
            }
            Console.WriteLine("Clique para retornar.");
            Console.ReadKey();
        }
        static void RelatorioVenda()
        {
            Console.WriteLine("Relatório de Vendas:");
            Console.WriteLine("========================================");
            double valorTotalVendas = 0;

            for (int i = 0; i < contadorVenda; i++)
            {
                string codigoProduto = vendas[i, 0];
                string codigoVendedor = vendas[i, 1];
                int quantidadeVendida = int.Parse(vendas[i, 2]);

                double valorProduto = double.Parse(produtos[ExisteProduto(codigoProduto), 2]);
                double valorVenda = valorProduto * quantidadeVendida;
                valorTotalVendas += valorVenda;

                Console.WriteLine("Produto: " + codigoProduto + " | Vendedor: " + codigoVendedor + " | Valor: " + valorVenda.ToString("C"));

            }

            Console.WriteLine("========================================");
            Console.WriteLine("Valor Total das Vendas: " + valorTotalVendas.ToString("C"));
            Console.ReadKey();

        }
        static void RelatorioFuncionario()
        {
            Console.WriteLine("Relatório de Vendas por Funcionário:");
            Console.WriteLine("========================================");
            Console.Write("Informe o código do funcionário: ");
            string codigoFuncionario = Console.ReadLine();

            double valorTotalVendasFuncionario = 0;

            for (int i = 0; i < contadorVenda; i++)
            {
                if (vendas[i, 1] == codigoFuncionario)
                {
                    string codigoProduto = vendas[i, 0];
                    int quantidadeVendida = int.Parse(vendas[i, 2]);

                    double valorProduto = double.Parse(produtos[ExisteProduto(codigoProduto), 2]);
                    double valorVenda = valorProduto * quantidadeVendida;
                    valorTotalVendasFuncionario += valorVenda;

                    Console.WriteLine("Produto: " + codigoProduto + " | Quantidade: " + quantidadeVendida + " | Valor: " + valorVenda.ToString("C"));
                }
            }

            Console.WriteLine("========================================");
            Console.WriteLine("Total de Vendas do Funcionário: " + valorTotalVendasFuncionario.ToString("C"));
            Console.WriteLine("Comissão (10%): " + (valorTotalVendasFuncionario * 0.10).ToString("C"));
            Console.ReadKey();
        }
        static int ExisteProduto(string codigo)
        {
            for (int i = 0; i < 100; i++)
            {
                if (produtos[i, 0] == codigo)
                {
                    return i;
                }
            }
            return -1;
        }
        static bool AtualizaEstoque(int quantidadeVendida, int linhaProduto)
        {
            if (quantidadeVendida <= Convert.ToInt32(produtos[linhaProduto, 3]))
            {
                produtos[linhaProduto, 3] = (Convert.ToInt32(produtos[linhaProduto, 3]) - quantidadeVendida).ToString();
                return true;
            }
            return false;
        }
    }
}
