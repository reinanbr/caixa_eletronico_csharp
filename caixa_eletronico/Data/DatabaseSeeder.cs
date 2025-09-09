using caixa_eletronico.Models;
using System;
using System.Diagnostics;
namespace caixa_eletronico.Data
{
    public static class DatabaseSeeder
    {
        public static void SeedDatabase(DatabaseHelper dbHelper)
        {
            // Verificar se já existem produtos para evitar duplicação
            var produtos = dbHelper.ObterTodosProdutos();
            Debug.WriteLine("Verificando a quantidade de produtos...");
            Debug.WriteLine(produtos.Count);
            if (produtos.Count > 0)
            {
                Console.WriteLine("Banco de dados já contém dados.");
                return;
            }

            // Produtos fictícios para teste
            var produtosFicticios = new List<Produto>
            {
                new Produto { Nome = "Arroz Branco 5kg", Codigo = "001", Preco = 25.90m, PrecoCusto = 18.50m, Estoque = 50, DataCadastro = DateTime.Now.AddDays(-30) },
                new Produto { Nome = "Feijão Preto 1kg", Codigo = "002", Preco = 8.50m, PrecoCusto = 6.20m, Estoque = 75, DataCadastro = DateTime.Now.AddDays(-25) },
                new Produto { Nome = "Açúcar Cristal 1kg", Codigo = "003", Preco = 4.90m, PrecoCusto = 3.50m, Estoque = 100, DataCadastro = DateTime.Now.AddDays(-28) },
                new Produto { Nome = "Óleo de Soja 900ml", Codigo = "004", Preco = 6.80m, PrecoCusto = 4.90m, Estoque = 60, DataCadastro = DateTime.Now.AddDays(-20) },
                new Produto { Nome = "Leite Integral 1L", Codigo = "005", Preco = 5.20m, PrecoCusto = 3.80m, Estoque = 40, DataCadastro = DateTime.Now.AddDays(-15) },
                new Produto { Nome = "Pão de Forma", Codigo = "006", Preco = 4.50m, PrecoCusto = 2.80m, Estoque = 25, DataCadastro = DateTime.Now.AddDays(-10) },
                new Produto { Nome = "Refrigerante Cola 2L", Codigo = "007", Preco = 8.90m, PrecoCusto = 6.50m, Estoque = 30, DataCadastro = DateTime.Now.AddDays(-12) },
                new Produto { Nome = "Macarrão Espaguete 500g", Codigo = "008", Preco = 3.80m, PrecoCusto = 2.50m, Estoque = 80, DataCadastro = DateTime.Now.AddDays(-18) },
                new Produto { Nome = "Sabonete Líquido 250ml", Codigo = "009", Preco = 7.20m, PrecoCusto = 5.10m, Estoque = 35, DataCadastro = DateTime.Now.AddDays(-8) },
                new Produto { Nome = "Detergente Neutro 500ml", Codigo = "010", Preco = 2.90m, PrecoCusto = 1.80m, Estoque = 45, DataCadastro = DateTime.Now.AddDays(-14) },
                new Produto { Nome = "Café em Pó 500g", Codigo = "011", Preco = 12.50m, PrecoCusto = 9.20m, Estoque = 55, DataCadastro = DateTime.Now.AddDays(-22) },
                new Produto { Nome = "Biscoito Cream Cracker", Codigo = "012", Preco = 3.20m, PrecoCusto = 2.10m, Estoque = 70, DataCadastro = DateTime.Now.AddDays(-16) },
                new Produto { Nome = "Shampoo 400ml", Codigo = "013", Preco = 15.80m, PrecoCusto = 11.50m, Estoque = 20, DataCadastro = DateTime.Now.AddDays(-9) },
                new Produto { Nome = "Papel Higiênico 4 Rolos", Codigo = "014", Preco = 8.70m, PrecoCusto = 6.30m, Estoque = 40, DataCadastro = DateTime.Now.AddDays(-11) },
                new Produto { Nome = "Iogurte Natural 170g", Codigo = "015", Preco = 2.80m, PrecoCusto = 1.90m, Estoque = 65, DataCadastro = DateTime.Now.AddDays(-5) }
            };

            // Inserir produtos
            foreach (var produto in produtosFicticios)
            {
                try
                {
                    dbHelper.InserirProduto(produto);
                    Console.WriteLine($"Produto inserido: {produto.Nome}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao inserir produto {produto.Nome}: {ex.Message}");
                }
            }

            // Criar vendas fictícias
            CriarVendasFicticias(dbHelper);

            Console.WriteLine("Banco de dados populado com sucesso!");
        }

        private static void CriarVendasFicticias(DatabaseHelper dbHelper)
        {
            var produtos = dbHelper.ObterTodosProdutos();
            var random = new Random();
            var formasPagamento = new[] { "Dinheiro", "Cartão de Débito", "Cartão de Crédito", "PIX" };

            // Criar 20 vendas fictícias nos últimos 30 dias
            for (int i = 0; i < 20; i++)
            {
                var dataVenda = DateTime.Now.AddDays(-random.Next(0, 30));
                var venda = new Venda
                {
                    DataVenda = dataVenda,
                    FormaPagamento = formasPagamento[random.Next(formasPagamento.Length)],
                    Itens = new List<ItemVenda>()
                };

                // Adicionar 1-5 itens por venda
                int quantidadeItens = random.Next(1, 6);
                var produtosUsados = new HashSet<int>();

                for (int j = 0; j < quantidadeItens; j++)
                {
                    var produto = produtos[random.Next(produtos.Count)];
                    
                    // Evitar produtos duplicados na mesma venda
                    if (produtosUsados.Contains(produto.Id))
                        continue;
                    
                    produtosUsados.Add(produto.Id);

                    int quantidade = random.Next(1, 4); // 1 a 3 unidades
                    decimal subtotal = produto.Preco * quantidade;
                    decimal lucroPorItem = (produto.Preco - produto.PrecoCusto) * quantidade;

                    var item = new ItemVenda
                    {
                        ProdutoId = produto.Id,
                        NomeProduto = produto.Nome,
                        Quantidade = quantidade,
                        PrecoUnitario = produto.Preco,
                        PrecoCusto = produto.PrecoCusto,
                        Subtotal = subtotal,
                        Lucro = lucroPorItem
                    };

                    venda.Itens.Add(item);
                }

                // Calcular totais da venda
                venda.Total = venda.Itens.Sum(i => i.Subtotal);
                venda.Lucro = venda.Itens.Sum(i => i.Lucro);

                try
                {
                    dbHelper.InserirVenda(venda);
                    Console.WriteLine($"Venda criada: {venda.DataVenda:dd/MM/yyyy} - Total: R$ {venda.Total:F2}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao criar venda: {ex.Message}");
                }
            }
        }
    }
}