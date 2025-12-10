using AutomaticStock.Enums;

namespace AutomaticStock.Models
{
    public class Movimentacao
    {
        public int Id { get; set; }
        public DateTime Data { get; set; } = DateTime.Now;
        public decimal Quantidade { get; set; }
        public TipoMovimentacao Tipo { get; set; }
        
        // Foreign Key
        public int ProdutoId { get; set; }
        
        // Navigation Property (ADICIONAR)
        public Produto Produto { get; set; }
    }
}