namespace caixa_eletronico.Models
{
    public class Venda
    {
        public int Id { get; set; }
        public DateTime DataVenda { get; set; }
        public decimal Total { get; set; }
        public decimal Lucro { get; set; }
        public string FormaPagamento { get; set; } = string.Empty;
        public List<ItemVenda> Itens { get; set; } = new();
    }

    public class ItemVenda
    {
        public int Id { get; set; }
        public int VendaId { get; set; }
        public int ProdutoId { get; set; }
        public string NomeProduto { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal PrecoCusto { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Lucro { get; set; }
    }
}