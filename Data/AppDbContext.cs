using Microsoft.EntityFrameworkCore;
using AutomaticStock.Models;

namespace AutomaticStock.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Movimentacao> Movimentacoes { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // SQLite - cria um arquivo .db na pasta do projeto
            optionsBuilder.UseSqlite("Data Source=automaticstock.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movimentacao>()
                .HasOne(m => m.Produto)
                .WithMany(p => p.Movimentacoes)
                .HasForeignKey(m => m.ProdutoId);

            modelBuilder.Entity<Usuario>().HasData(
                new Usuario 
                { 
                    Id = 1, 
                    IdUsuario = "admin", 
                    Nome = "Administrador", 
                    Tipo = "Admin", 
                    Senha = "123" 
                }
            );
        }
    }
}