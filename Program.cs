using AutomaticStock.Data;
using AutomaticStock.Models;
using AutomaticStock.Services;
using AutomaticStock.Enums;

using Microsoft.EntityFrameworkCore;
using System;

namespace AutomaticStock
{
    class Program
    {
        static void Main(string[] args)
        {
            // Configurar e criar banco de dados se não existir
            using var context = new AppDbContext();
            context.Database.EnsureCreated();

            Console.WriteLine("=== 🚀 AUTOMATICSTOCK - SSS ===");
    
        // Cria o contexto


    
        
                
            var authService = new AutenticacaoService(context);
            var usuario = RealizarLogin(authService);
            if (usuario == null) return;

            Console.WriteLine($"\nBem-vindo, {usuario.Nome} ({usuario.Tipo})!\n");

            // Inicializar serviços com contexto
            var estoqueService = new EstoqueService(context);
            var alertaService = new AlertaService(context);

            MenuPrincipal(estoqueService, alertaService);
        }

        static Usuario RealizarLogin(AutenticacaoService authService)
        {
            Console.Write("Usuário: ");
            string user = Console.ReadLine();
            Console.Write("Senha: ");
            string senha = Console.ReadLine();

            return authService.Login(user, senha);
        }

        static void MenuPrincipal(EstoqueService estoqueService, AlertaService alertaService)
        {
            while (true)
            {
                Console.WriteLine("\n=== MENU PRINCIPAL ===");
                Console.WriteLine("1. Cadastrar Produto");
                Console.WriteLine("2. Registrar Entrada/Saída");
                Console.WriteLine("3. Consultar Estoque");
                Console.WriteLine("4. Ver Alertas");
                Console.WriteLine("5. Ver Movimentações");
                Console.WriteLine("6. Sair");
                Console.Write("Escolha: ");

                switch (Console.ReadLine())
                {
                    case "1": CadastrarProduto(estoqueService); break;
                    case "2": RegistrarMovimentacao(estoqueService); break;
                    case "3": ConsultarEstoque(estoqueService); break;
                    case "4": alertaService.ExibirAlertas(); break;
                    case "5": VerMovimentacoes(estoqueService); break;
                    case "6": return;
                    default: Console.WriteLine("Opção inválida."); break;
                }
            }
        }

        static void CadastrarProduto(EstoqueService estoqueService)
        {
            Console.WriteLine("\n--- Cadastro de Produto ---");
            var p = new Produto();

            Console.Write("Nome: ");
            p.Nome = Console.ReadLine();
            Console.Write("Quantidade Inicial: ");
            p.Quantidade = decimal.Parse(Console.ReadLine());
            Console.Write("Data de Validade (dd/mm/aaaa): ");
            p.Validade = DateTime.Parse(Console.ReadLine());
            Console.Write("Nível Mínimo: ");
            p.NivelMinimo = decimal.Parse(Console.ReadLine());

            estoqueService.CadastrarProduto(p);
            Console.WriteLine($"✅ Produto '{p.Nome}' cadastrado (ID: {p.Id}).");
        }

        static void RegistrarMovimentacao(EstoqueService estoqueService)
        {
            Console.WriteLine("\n--- Registrar Movimentação ---");
            var produtos = estoqueService.ListarEstoque();
            if (!produtos.Any())
            {
                Console.WriteLine("Nenhum produto cadastrado.");
                return;
            }

            foreach (var p in produtos)
                Console.WriteLine($"{p.Id}. {p.Nome} (Estoque: {p.Quantidade})");

            Console.Write("ID do Produto: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Tipo (E = Entrada, S = Saída): ");
            var tipo = Console.ReadLine().ToUpper() == "E" ? TipoMovimentacao.Entrada : TipoMovimentacao.Saida;
            Console.Write("Quantidade: ");
            decimal qtd = decimal.Parse(Console.ReadLine());

            try
            {
                estoqueService.RegistrarMovimentacao(id, qtd, tipo);
                Console.WriteLine("✅ Movimentação registrada com sucesso.");
                Console.WriteLine("✅ Módulos integrados (Produção/Vendas/Estoque).");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro: {ex.Message}");
            }
        }

        static void ConsultarEstoque(EstoqueService estoqueService)
        {
            Console.WriteLine("\n--- ESTOQUE ATUAL (TEMPO REAL) ---");
            var produtos = estoqueService.ListarEstoque();
            if (!produtos.Any())
            {
                Console.WriteLine("Estoque vazio.");
                return;
            }

            Console.WriteLine("ID | Nome | Quantidade | Validade | Mínimo");
            foreach (var p in produtos)
                Console.WriteLine($"{p.Id} | {p.Nome} | {p.Quantidade} | {p.Validade:dd/MM/yyyy} | {p.NivelMinimo}");
        }

        static void VerMovimentacoes(EstoqueService estoqueService)
        {
            Console.WriteLine("\n--- HISTÓRICO DE MOVIMENTAÇÕES ---");
            var movs = estoqueService.ListarMovimentacoes();
            if (!movs.Any())
            {
                Console.WriteLine("Nenhuma movimentação.");
                return;
            }

            foreach (var m in movs)
            {
                Console.WriteLine($"{m.Data:dd/MM/yyyy HH:mm} | {m.Produto.Nome} | {m.Tipo} | {m.Quantidade}");
            }
        }
    }
}