namespace AutomaticStock.Models
{
    public class Usuario
    {
        public int Id { get; set; }  // ADICIONAR ESTA LINHA
        public string IdUsuario { get; set; }
        public string Nome { get; set; }
        public string Tipo { get; set; }
        public string Senha { get; set; }
    }
}