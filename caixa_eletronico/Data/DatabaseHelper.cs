using Microsoft.Data.Sqlite;
using caixa_eletronico.Models;
using System.Data;


namespace caixa_eletronico.Data
{
    public class DatabaseHelper
    {
        private readonly string connectionString;

        public DatabaseHelper()
        {
            string dbPath = Path.Combine(Application.StartupPath, "supermercado.db");
            connectionString = $"Data Source={dbPath}";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            // Criar tabela de produtos
            string createProdutosTable = @"
                CREATE TABLE IF NOT EXISTS Produtos (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nome TEXT NOT NULL,
                    Codigo TEXT UNIQUE NOT NULL,
                    Preco DECIMAL(10,2) NOT NULL,
                    PrecoCusto DECIMAL(10,2) NOT NULL,
                    Estoque INTEGER NOT NULL,
                    DataCadastro DATETIME DEFAULT CURRENT_TIMESTAMP
                )";

            // Criar tabela de vendas
            string createVendasTable = @"
                CREATE TABLE IF NOT EXISTS Vendas (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    DataVenda DATETIME DEFAULT CURRENT_TIMESTAMP,
                    Total DECIMAL(10,2) NOT NULL,
                    Lucro DECIMAL(10,2) NOT NULL,
                    FormaPagamento TEXT NOT NULL
                )";

            // Criar tabela de itens de venda
            string createItensVendaTable = @"
                CREATE TABLE IF NOT EXISTS ItensVenda (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    VendaId INTEGER NOT NULL,
                    ProdutoId INTEGER NOT NULL,
                    NomeProduto TEXT NOT NULL,
                    Quantidade INTEGER NOT NULL,
                    PrecoUnitario DECIMAL(10,2) NOT NULL,
                    PrecoCusto DECIMAL(10,2) NOT NULL,
                    Subtotal DECIMAL(10,2) NOT NULL,
                    Lucro DECIMAL(10,2) NOT NULL,
                    FOREIGN KEY (VendaId) REFERENCES Vendas(Id),
                    FOREIGN KEY (ProdutoId) REFERENCES Produtos(Id)
                )";

            using var command = connection.CreateCommand();
            command.CommandText = createProdutosTable;
            command.ExecuteNonQuery();

            command.CommandText = createVendasTable;
            command.ExecuteNonQuery();

            command.CommandText = createItensVendaTable;
            command.ExecuteNonQuery();
        }

        // Métodos para Produtos
        public void InserirProduto(Produto produto)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = @"
                INSERT INTO Produtos (Nome, Codigo, Preco, PrecoCusto, Estoque, DataCadastro)
                VALUES (@Nome, @Codigo, @Preco, @PrecoCusto, @Estoque, @DataCadastro)";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Nome", produto.Nome);
            command.Parameters.AddWithValue("@Codigo", produto.Codigo);
            command.Parameters.AddWithValue("@Preco", produto.Preco);
            command.Parameters.AddWithValue("@PrecoCusto", produto.PrecoCusto);
            command.Parameters.AddWithValue("@Estoque", produto.Estoque);
            command.Parameters.AddWithValue("@DataCadastro", produto.DataCadastro);

            command.ExecuteNonQuery();
        }

        public void AtualizarProduto(Produto produto)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = @"
                UPDATE Produtos 
                SET Nome = @Nome, Preco = @Preco, PrecoCusto = @PrecoCusto, Estoque = @Estoque
                WHERE Id = @Id";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", produto.Id);
            command.Parameters.AddWithValue("@Nome", produto.Nome);
            command.Parameters.AddWithValue("@Preco", produto.Preco);
            command.Parameters.AddWithValue("@PrecoCusto", produto.PrecoCusto);
            command.Parameters.AddWithValue("@Estoque", produto.Estoque);

            command.ExecuteNonQuery();
        }

        public void ExcluirProduto(int id)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "DELETE FROM Produtos WHERE Id = @Id";
            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            command.ExecuteNonQuery();
        }

        public List<Produto> ObterTodosProdutos()
        {
            var produtos = new List<Produto>();

            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "SELECT * FROM Produtos ORDER BY Nome";
            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                produtos.Add(new Produto
                {
                    Id = reader.GetInt32("Id"),
                    Nome = reader.GetString("Nome"),
                    Codigo = reader.GetString("Codigo"),
                    Preco = reader.GetDecimal("Preco"),
                    PrecoCusto = reader.GetDecimal("PrecoCusto"),
                    Estoque = reader.GetInt32("Estoque"),
                    DataCadastro = reader.GetDateTime("DataCadastro")
                });
            }

            return produtos;
        }

        public Produto? ObterProdutoPorCodigo(string codigo)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "SELECT * FROM Produtos WHERE Codigo = @Codigo";
            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Codigo", codigo);
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Produto
                {
                    Id = reader.GetInt32("Id"),
                    Nome = reader.GetString("Nome"),
                    Codigo = reader.GetString("Codigo"),
                    Preco = reader.GetDecimal("Preco"),
                    PrecoCusto = reader.GetDecimal("PrecoCusto"),
                    Estoque = reader.GetInt32("Estoque"),
                    DataCadastro = reader.GetDateTime("DataCadastro")
                };
            }

            return null;
        }

        public void AtualizarEstoque(int produtoId, int novaQuantidade)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "UPDATE Produtos SET Estoque = @Estoque WHERE Id = @Id";
            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", produtoId);
            command.Parameters.AddWithValue("@Estoque", novaQuantidade);
            command.ExecuteNonQuery();
        }

        // Métodos para Vendas
        public int InserirVenda(Venda venda)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                // Inserir venda
                string sqlVenda = @"
                    INSERT INTO Vendas (DataVenda, Total, Lucro, FormaPagamento)
                    VALUES (@DataVenda, @Total, @Lucro, @FormaPagamento);
                    SELECT last_insert_rowid();";

                using var commandVenda = new SqliteCommand(sqlVenda, connection, transaction);
                commandVenda.Parameters.AddWithValue("@DataVenda", venda.DataVenda);
                commandVenda.Parameters.AddWithValue("@Total", venda.Total);
                commandVenda.Parameters.AddWithValue("@Lucro", venda.Lucro);
                commandVenda.Parameters.AddWithValue("@FormaPagamento", venda.FormaPagamento);

                int vendaId = Convert.ToInt32(commandVenda.ExecuteScalar());

                // Inserir itens da venda
                string sqlItem = @"
                    INSERT INTO ItensVenda (VendaId, ProdutoId, NomeProduto, Quantidade, PrecoUnitario, PrecoCusto, Subtotal, Lucro)
                    VALUES (@VendaId, @ProdutoId, @NomeProduto, @Quantidade, @PrecoUnitario, @PrecoCusto, @Subtotal, @Lucro)";

                foreach (var item in venda.Itens)
                {
                    using var commandItem = new SqliteCommand(sqlItem, connection, transaction);
                    commandItem.Parameters.AddWithValue("@VendaId", vendaId);
                    commandItem.Parameters.AddWithValue("@ProdutoId", item.ProdutoId);
                    commandItem.Parameters.AddWithValue("@NomeProduto", item.NomeProduto);
                    commandItem.Parameters.AddWithValue("@Quantidade", item.Quantidade);
                    commandItem.Parameters.AddWithValue("@PrecoUnitario", item.PrecoUnitario);
                    commandItem.Parameters.AddWithValue("@PrecoCusto", item.PrecoCusto);
                    commandItem.Parameters.AddWithValue("@Subtotal", item.Subtotal);
                    commandItem.Parameters.AddWithValue("@Lucro", item.Lucro);
                    commandItem.ExecuteNonQuery();

                    // Atualizar estoque
                    var produto = ObterProdutoPorId(item.ProdutoId);
                    if (produto != null)
                    {
                        AtualizarEstoque(item.ProdutoId, produto.Estoque - item.Quantidade);
                    }
                }

                transaction.Commit();
                return vendaId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private Produto? ObterProdutoPorId(int id)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = "SELECT * FROM Produtos WHERE Id = @Id";
            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Produto
                {
                    Id = reader.GetInt32("Id"),
                    Nome = reader.GetString("Nome"),
                    Codigo = reader.GetString("Codigo"),
                    Preco = reader.GetDecimal("Preco"),
                    PrecoCusto = reader.GetDecimal("PrecoCusto"),
                    Estoque = reader.GetInt32("Estoque"),
                    DataCadastro = reader.GetDateTime("DataCadastro")
                };
            }

            return null;
        }

        public List<Venda> ObterVendasPorPeriodo(DateTime dataInicio, DateTime dataFim)
        {
            var vendas = new List<Venda>();

            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = @"
                SELECT v.*, i.Id as ItemId, i.ProdutoId, i.NomeProduto, i.Quantidade, 
                       i.PrecoUnitario, i.PrecoCusto, i.Subtotal, i.Lucro as LucroItem
                FROM Vendas v
                LEFT JOIN ItensVenda i ON v.Id = i.VendaId
                WHERE DATE(v.DataVenda) BETWEEN DATE(@DataInicio) AND DATE(@DataFim)
                ORDER BY v.DataVenda DESC, v.Id, i.Id";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@DataInicio", dataInicio.Date);
            command.Parameters.AddWithValue("@DataFim", dataFim.Date);
            using var reader = command.ExecuteReader();

            Venda? vendaAtual = null;

            while (reader.Read())
            {
                int vendaId = reader.GetInt32("Id");

                if (vendaAtual == null || vendaAtual.Id != vendaId)
                {
                    vendaAtual = new Venda
                    {
                        Id = vendaId,
                        DataVenda = reader.GetDateTime("DataVenda"),
                        Total = reader.GetDecimal("Total"),
                        Lucro = reader.GetDecimal("Lucro"),
                        FormaPagamento = reader.GetString("FormaPagamento"),
                        Itens = new List<ItemVenda>()
                    };
                    vendas.Add(vendaAtual);
                }

                if (!reader.IsDBNull("ItemId"))
                {
                    vendaAtual.Itens.Add(new ItemVenda
                    {
                        Id = reader.GetInt32("ItemId"),
                        VendaId = vendaId,
                        ProdutoId = reader.GetInt32("ProdutoId"),
                        NomeProduto = reader.GetString("NomeProduto"),
                        Quantidade = reader.GetInt32("Quantidade"),
                        PrecoUnitario = reader.GetDecimal("PrecoUnitario"),
                        PrecoCusto = reader.GetDecimal("PrecoCusto"),
                        Subtotal = reader.GetDecimal("Subtotal"),
                        Lucro = reader.GetDecimal("LucroItem")
                    });
                }
            }

            return vendas;
        }

        public decimal ObterLucroPorPeriodo(DateTime dataInicio, DateTime dataFim)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            string sql = @"
                SELECT COALESCE(SUM(Lucro), 0) 
                FROM Vendas 
                WHERE DATE(DataVenda) BETWEEN DATE(@DataInicio) AND DATE(@DataFim)";

            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@DataInicio", dataInicio.Date);
            command.Parameters.AddWithValue("@DataFim", dataFim.Date);

            return Convert.ToDecimal(command.ExecuteScalar());
        }
    }
    // Example for Produto.cs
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

    // If Venda is not defined anywhere in your project, you need to define it.
    // Here is a minimal definition based on usage in DatabaseHelper:

    public class Venda
    {
        public int Id { get; set; }
        public DateTime DataVenda { get; set; }
        public decimal Total { get; set; }
        public decimal Lucro { get; set; }
        public string FormaPagamento { get; set; } = string.Empty;
        public List<ItemVenda> Itens { get; set; } = new List<ItemVenda>();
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