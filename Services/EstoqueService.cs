using AutomaticStock.Data;
using AutomaticStock.Models;
using AutomaticStock.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutomaticStock.Services
{
    public class EstoqueService
    {
        private readonly AppDbContext _context;

        public EstoqueService(AppDbContext context)
        {
            _context = context;
        }

        public void CadastrarProduto(Produto produto)
        {
            _context.Produtos.Add(produto);
            _context.SaveChanges();
        }

        public void RegistrarMovimentacao(int produtoId, decimal quantidade, TipoMovimentacao tipo)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var produto = _context.Produtos.Find(produtoId);
                if (produto == null) throw new Exception("Produto não encontrado.");

                if (tipo == TipoMovimentacao.Saida && quantidade > produto.Quantidade)
                    throw new Exception("Estoque insuficiente.");

                var mov = new Movimentacao
                {
                    ProdutoId = produtoId,
                    Quantidade = quantidade,
                    Tipo = tipo,
                    Data = DateTime.Now
                };

                _context.Movimentacoes.Add(mov);

                if (tipo == TipoMovimentacao.Entrada)
                    produto.Quantidade += quantidade;
                else
                    produto.Quantidade -= quantidade;

                _context.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public List<Produto> ListarEstoque()
        {
            return _context.Produtos.ToList();
        }

        public List<Movimentacao> ListarMovimentacoes()
        {
            return _context.Movimentacoes.Include(m => m.Produto)
            .Include(m => m.Produto)
            .ToList();
        }
    }
}