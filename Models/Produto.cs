using System.Collections.Generic;

namespace AutomaticStock.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Quantidade { get; set; }
        public DateTime Validade { get; set; }
        public decimal NivelMinimo { get; set; }
        
        // Navigation Property (opcional, mas útil)
        public ICollection<Movimentacao> Movimentacoes { get; set; } = new List<Movimentacao>();
    }
}