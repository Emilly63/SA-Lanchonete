using AutomaticStock.Data;
using AutomaticStock.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutomaticStock.Services
{
    public class AlertaService
    {
        private readonly AppDbContext _context;

        // CONSTRUTOR CORRETO
        public AlertaService(AppDbContext context)
        {
            _context = context;
        }

        public List<Produto> VerificarProdutosProximosVencimento(int diasAntecedencia = 7)
        {
            DateTime hoje = DateTime.Now;
            return _context.Produtos
                .Where(p => p.Validade <= hoje.AddDays(diasAntecedencia) && p.Validade > hoje)
                .ToList();
        }

        public List<Produto> VerificarEstoqueBaixo()
        {
            return _context.Produtos
                .Where(p => p.Quantidade <= p.NivelMinimo)
                .ToList();
        }

        public void ExibirAlertas()
        {
            var vencendo = VerificarProdutosProximosVencimento();
            var baixo = VerificarEstoqueBaixo();

            if (!vencendo.Any() && !baixo.Any())
            {
                Console.WriteLine("✅ Nenhum alerta no momento.");
                return;
            }

            if (vencendo.Any())
            {
                Console.WriteLine("\n⚠️ PRODUTOS PRÓXIMOS DO VENCIMENTO:");
                foreach (var p in vencendo)
                    Console.WriteLine($"   {p.Nome} → Vence em {p.Validade:dd/MM/yyyy}");
            }

            if (baixo.Any())
            {
                Console.WriteLine("\n⚠️ ESTOQUE ABAIXO DO MÍNIMO:");
                foreach (var p in baixo)
                    Console.WriteLine($"   {p.Nome} → {p.Quantidade} (Mín: {p.NivelMinimo})");
            }
        }
    }
}