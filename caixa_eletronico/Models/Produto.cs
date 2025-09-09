namespace caixa_eletronico.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public decimal PrecoCusto { get; set; }
        public int Estoque { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}