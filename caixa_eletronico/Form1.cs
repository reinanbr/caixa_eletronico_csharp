using caixa_eletronico.Data;
using caixa_eletronico.Models;

namespace caixa_eletronico
{
    public partial class Form1 : Form
    {
        private DatabaseHelper dbHelper;
        private List<caixa_eletronico.Models.ItemVenda> itensVenda = new List<caixa_eletronico.Models.ItemVenda>();
        private decimal totalVenda = 0;

        public Form1()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CarregarProdutos();
            ConfigurarDataGridViews();
        }

        private void CarregarProdutos()
        {
            try
            {
                var produtos = dbHelper.ObterTodosProdutos();
                dgvProdutos.DataSource = produtos;
                
                // Configure column headers if needed
                if (dgvProdutos.Columns.Count > 0)
                {
                    dgvProdutos.Columns["Id"].HeaderText = "ID";
                    dgvProdutos.Columns["Nome"].HeaderText = "Nome";
                    dgvProdutos.Columns["Codigo"].HeaderText = "Código";
                    dgvProdutos.Columns["Preco"].HeaderText = "Preço";
                    dgvProdutos.Columns["PrecoCusto"].HeaderText = "Preço Custo";
                    dgvProdutos.Columns["Estoque"].HeaderText = "Estoque";
                    dgvProdutos.Columns["DataCadastro"].HeaderText = "Data Cadastro";
                    
                    // Format price columns
                    dgvProdutos.Columns["Preco"].DefaultCellStyle.Format = "C2";
                    dgvProdutos.Columns["PrecoCusto"].DefaultCellStyle.Format = "C2";
                    dgvProdutos.Columns["DataCadastro"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar produtos: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarDataGridViews()
        {
            // Configure other DataGridViews if needed
            // For example, set up columns for dgvItensVenda
        }

        private void BtnFinalizarVenda_Click(object sender, EventArgs e)
        {
            // TODO: Implement the logic to finalize the sale
            MessageBox.Show("Venda finalizada!");
        }

        private void BtnSalvarProduto_Click(object sender, EventArgs e)
        {
            // TODO: Implement logic to save product information
            MessageBox.Show("Produto salvo com sucesso!");
        }

        private void DgvProdutos_SelectionChanged(object sender, EventArgs e)
        {
            // TODO: Add logic to handle selection change in dgvProdutos
            // For example, you might want to update fields with the selected product's data
        }
        // Add this method to your Form1 class to fix CS0103
        private void BtnLimparVenda_Click(object sender, EventArgs e)
        {
            // Clear the items in the venda DataGridView
            dgvItensVenda.Rows.Clear();
            // Reset the total label
            lblTotal.Text = "Total: R$ 0,00";
            // Reset the payment method selection
            cmbFormaPagamento.SelectedIndex = -1;
            // Optionally, clear the product code textbox
            txtCodigoProduto.Text = string.Empty;
        }
        // Add this method to handle the KeyPress event for txtCodigoProduto
        private void TxtCodigoProduto_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Example: Only allow digits and control characters (e.g., backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        // Add this method to your Form1 class to fix CS0103 for BtnAdicionarProduto_Click
        private void BtnAdicionarProduto_Click(object sender, EventArgs e)
        {
            try
            {
                string codigoProduto = txtCodigoProduto.Text.Trim();
                
                if (string.IsNullOrEmpty(codigoProduto))
                {
                    MessageBox.Show("Digite o código do produto.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCodigoProduto.Focus();
                    return;
                }

                // Buscar produto pelo código
                var produto = dbHelper.ObterProdutoPorCodigo(codigoProduto);
                
                if (produto == null)
                {
                    MessageBox.Show("Produto não encontrado.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCodigoProduto.Clear();
                    txtCodigoProduto.Focus();
                    return;
                }

                if (produto.Estoque <= 0)
                {
                    MessageBox.Show("Produto sem estoque.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCodigoProduto.Clear();
                    txtCodigoProduto.Focus();
                    return;
                }

                // Verificar se o produto já está no carrinho
                var itemExistente = itensVenda.FirstOrDefault(i => i.ProdutoId == produto.Id);
                
                if (itemExistente != null)
                {
                    // Se já existe, aumenta a quantidade
                    if (itemExistente.Quantidade < produto.Estoque)
                    {
                        itemExistente.Quantidade++;
                        itemExistente.Subtotal = itemExistente.Quantidade * itemExistente.PrecoUnitario;
                        itemExistente.Lucro = itemExistente.Quantidade * (itemExistente.PrecoUnitario - itemExistente.PrecoCusto);
                    }
                    else
                    {
                        MessageBox.Show("Quantidade em estoque insuficiente.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtCodigoProduto.Clear();
                        txtCodigoProduto.Focus();
                        return;
                    }
                }
                else
                {
                    // Criar novo item de venda
                    var novoItem = new caixa_eletronico.Models.ItemVenda
                    {
                        ProdutoId = produto.Id,
                        NomeProduto = produto.Nome,
                        Quantidade = 1,
                        PrecoUnitario = produto.Preco,
                        PrecoCusto = produto.PrecoCusto,
                        Subtotal = produto.Preco,
                        Lucro = produto.Preco - produto.PrecoCusto
                    };
                    
                    itensVenda.Add(novoItem);
                }

                // Atualizar o DataGridView
                AtualizarGridVenda();
                
                // Calcular e exibir o total
                CalcularTotal();
                
                // Limpar o campo de código
                txtCodigoProduto.Clear();
                txtCodigoProduto.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao adicionar produto: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AtualizarGridVenda()
        {
            // Criar uma lista para exibição no grid
            var itensParaGrid = itensVenda.Select(item => new
            {
                Codigo = item.ProdutoId,
                Produto = item.NomeProduto,
                Quantidade = item.Quantidade,
                PrecoUnitario = item.PrecoUnitario,
                Subtotal = item.Subtotal
            }).ToList();

            dgvItensVenda.DataSource = null;
            dgvItensVenda.DataSource = itensParaGrid;
            
            // Configurar cabeçalhos das colunas
            if (dgvItensVenda.Columns.Count > 0)
            {
                dgvItensVenda.Columns["Codigo"].HeaderText = "Código";
                dgvItensVenda.Columns["Produto"].HeaderText = "Produto";
                dgvItensVenda.Columns["Quantidade"].HeaderText = "Qtd";
                dgvItensVenda.Columns["PrecoUnitario"].HeaderText = "Preço Unit.";
                dgvItensVenda.Columns["Subtotal"].HeaderText = "Subtotal";
                
                // Formatar colunas de preço
                dgvItensVenda.Columns["PrecoUnitario"].DefaultCellStyle.Format = "C2";
                dgvItensVenda.Columns["Subtotal"].DefaultCellStyle.Format = "C2";
                
                // Ajustar largura das colunas
                dgvItensVenda.Columns["Codigo"].Width = 80;
                dgvItensVenda.Columns["Produto"].Width = 300;
                dgvItensVenda.Columns["Quantidade"].Width = 60;
                dgvItensVenda.Columns["PrecoUnitario"].Width = 100;
                dgvItensVenda.Columns["Subtotal"].Width = 100;
            }
        }

        private void CalcularTotal()
        {
            totalVenda = itensVenda.Sum(item => item.Subtotal);
            lblTotal.Text = $"Total: {totalVenda:C}";
        }
        
        private void BtnExcluirProduto_Click(object sender, EventArgs e)
        {
            // TODO: Implement logic to delete the selected product from dgvProdutos.
            // Example:
            // if (dgvProdutos.SelectedRows.Count > 0)
            // {
            //     // Remove product from your data source and refresh dgvProdutos.
            // }
        }
        private void BtnGerarRelatorio_Click(object sender, EventArgs e)
        {
            // TODO: Implement logic to generate the report and update dgvRelatorio and lblLucroTotal.
            // Example placeholder:
            // lblLucroTotal.Text = "Lucro Total: R$ 0,00";
        }
    }
}
