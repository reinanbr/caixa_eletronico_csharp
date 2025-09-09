namespace caixa_eletronico
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Panel mainPanel;
        private Panel sidebarPanel;
        private Panel contentPanel;
        private Panel topPanel;
        private TabControl tabControl1;
        private TabPage tabVenda;
        private TabPage tabProdutos;
        private TabPage tabRelatorios;
        
        // Modern sidebar buttons
        private Button btnVendas;
        private Button btnProdutos;
        private Button btnRelatorios;
        private Label lblTitle;
        private PictureBox pbLogo;
        
        // Controles da aba Venda
        private Panel panelVendaTop;
        private Panel panelVendaGrid;
        private Panel panelVendaBottom;
        private TextBox txtCodigoProduto;
        private Button btnAdicionarProduto;
        private DataGridView dgvItensVenda;
        private Label lblTotal;
        private ComboBox cmbFormaPagamento;
        private Button btnFinalizarVenda;
        private Button btnLimparVenda;
        private Label lblCodigoProduto;
        private Label lblFormaPagamento;
        
        // Controles da aba Produtos
        private Panel panelProdutoForm;
        private Panel panelProdutoGrid;
        private TextBox txtNomeProduto;
        private TextBox txtCodigoCadastro;
        private NumericUpDown numPreco;
        private NumericUpDown numPrecoCusto;
        private NumericUpDown numEstoque;
        private Button btnSalvarProduto;
        private Button btnExcluirProduto;
        private DataGridView dgvProdutos;
        private Label lblNomeProduto;
        private Label lblCodigoCadastro;
        private Label lblPreco;
        private Label lblPrecoCusto;
        private Label lblEstoque;
        
        // Controles da aba Relatórios
        private Panel panelRelatorioForm;
        private Panel panelRelatorioGrid;
        private DateTimePicker dtpDataInicio;
        private DateTimePicker dtpDataFim;
        private Button btnGerarRelatorio;
        private DataGridView dgvRelatorio;
        private Label lblLucroTotal;
        private Label lblDataInicio;
        private Label lblDataFim;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
         ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            // Initialize all components
            this.mainPanel = new Panel();
            this.sidebarPanel = new Panel();
            this.contentPanel = new Panel();
            this.topPanel = new Panel();
            this.tabControl1 = new TabControl();
            this.tabVenda = new TabPage();
            this.tabProdutos = new TabPage();
            this.tabRelatorios = new TabPage();
            
            // Sidebar buttons
            this.btnVendas = new Button();
            this.btnProdutos = new Button();
            this.btnRelatorios = new Button();
            this.lblTitle = new Label();
            this.pbLogo = new PictureBox();
            
            // Venda controls
            this.panelVendaTop = new Panel();
            this.panelVendaGrid = new Panel();
            this.panelVendaBottom = new Panel();
            this.txtCodigoProduto = new TextBox();
            this.btnAdicionarProduto = new Button();
            this.dgvItensVenda = new DataGridView();
            this.lblTotal = new Label();
            this.cmbFormaPagamento = new ComboBox();
            this.btnFinalizarVenda = new Button();
            this.btnLimparVenda = new Button();
            this.lblCodigoProduto = new Label();
            this.lblFormaPagamento = new Label();
            
            // Produto controls
            this.panelProdutoForm = new Panel();
            this.panelProdutoGrid = new Panel();
            this.txtNomeProduto = new TextBox();
            this.txtCodigoCadastro = new TextBox();
            this.numPreco = new NumericUpDown();
            this.numPrecoCusto = new NumericUpDown();
            this.numEstoque = new NumericUpDown();
            this.btnSalvarProduto = new Button();
            this.btnExcluirProduto = new Button();
            this.dgvProdutos = new DataGridView();
            this.lblNomeProduto = new Label();
            this.lblCodigoCadastro = new Label();
            this.lblPreco = new Label();
            this.lblPrecoCusto = new Label();
            this.lblEstoque = new Label();
            
            // Relatório controls
            this.panelRelatorioForm = new Panel();
            this.panelRelatorioGrid = new Panel();
            this.dtpDataInicio = new DateTimePicker();
            this.dtpDataFim = new DateTimePicker();
            this.btnGerarRelatorio = new Button();
            this.dgvRelatorio = new DataGridView();
            this.lblLucroTotal = new Label();
            this.lblDataInicio = new Label();
            this.lblDataFim = new Label();

            // Suspend layouts
            this.mainPanel.SuspendLayout();
            this.sidebarPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.topPanel.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabVenda.SuspendLayout();
            this.tabProdutos.SuspendLayout();
            this.tabRelatorios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItensVenda)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProdutos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRelatorio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPreco)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecoCusto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEstoque)).BeginInit();
            this.panelVendaTop.SuspendLayout();
            this.panelVendaGrid.SuspendLayout();
            this.panelVendaBottom.SuspendLayout();
            this.panelProdutoForm.SuspendLayout();
            this.panelProdutoGrid.SuspendLayout();
            this.panelRelatorioForm.SuspendLayout();
            this.panelRelatorioGrid.SuspendLayout(); this.SuspendLayout();
            this.SuspendLayout();

            // Main Panel
            this.mainPanel.BackColor = Color.FromArgb(248, 249, 250);
            this.mainPanel.Controls.Add(this.contentPanel);
            this.mainPanel.Controls.Add(this.sidebarPanel);
            this.mainPanel.Dock = DockStyle.Fill;
            this.mainPanel.Location = new Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new Size(1200, 700);
            this.mainPanel.TabIndex = 0;

            // Sidebar Panel
            this.sidebarPanel.BackColor = Color.FromArgb(33, 37, 41);
            this.sidebarPanel.Controls.Add(this.btnRelatorios);
            this.sidebarPanel.Controls.Add(this.btnProdutos);
            this.sidebarPanel.Controls.Add(this.btnVendas);
            this.sidebarPanel.Controls.Add(this.lblTitle);
            this.sidebarPanel.Controls.Add(this.pbLogo);
            this.sidebarPanel.Dock = DockStyle.Left;
            this.sidebarPanel.Location = new Point(0, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Size = new Size(250, 700);
            this.sidebarPanel.TabIndex = 0;

            // Logo
            this.pbLogo.BackColor = Color.FromArgb(0, 123, 255);
            this.pbLogo.Location = new Point(20, 20);
            this.pbLogo.Name = "pbLogo";
            this.pbLogo.Size = new Size(50, 50);
            this.pbLogo.TabIndex = 0;
            this.pbLogo.TabStop = false;

            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(20, 80);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(180, 32);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "SuperMarket";

            // Modern Sidebar Buttons
            this.btnVendas.BackColor = Color.FromArgb(0, 123, 255);
            this.btnVendas.FlatAppearance.BorderSize = 0;
            this.btnVendas.FlatStyle = FlatStyle.Flat;
            this.btnVendas.Font = new Font("Segoe UI", 12F);
            this.btnVendas.ForeColor = Color.White;
            this.btnVendas.Location = new Point(20, 140);
            this.btnVendas.Name = "btnVendas";
            this.btnVendas.Size = new Size(210, 50);
            this.btnVendas.TabIndex = 2;
            this.btnVendas.Text = "🛒 Vendas";
            this.btnVendas.TextAlign = ContentAlignment.MiddleLeft;
            this.btnVendas.UseVisualStyleBackColor = false;
            this.btnVendas.Click += (s, e) => tabControl1.SelectedTab = tabVenda;

            this.btnProdutos.BackColor = Color.FromArgb(52, 58, 64);
            this.btnProdutos.FlatAppearance.BorderSize = 0;
            this.btnProdutos.FlatStyle = FlatStyle.Flat;
            this.btnProdutos.Font = new Font("Segoe UI", 12F);
            this.btnProdutos.ForeColor = Color.White;
            this.btnProdutos.Location = new Point(20, 200);
            this.btnProdutos.Name = "btnProdutos";
            this.btnProdutos.Size = new Size(210, 50);
            this.btnProdutos.TabIndex = 3;
            this.btnProdutos.Text = "📦 Produtos";
            this.btnProdutos.TextAlign = ContentAlignment.MiddleLeft;
            this.btnProdutos.UseVisualStyleBackColor = false;
            this.btnProdutos.Click += (s, e) => tabControl1.SelectedTab = tabProdutos;

            this.btnRelatorios.BackColor = Color.FromArgb(52, 58, 64);
            this.btnRelatorios.FlatAppearance.BorderSize = 0;
            this.btnRelatorios.FlatStyle = FlatStyle.Flat;
            this.btnRelatorios.Font = new Font("Segoe UI", 12F);
            this.btnRelatorios.ForeColor = Color.White;
            this.btnRelatorios.Location = new Point(20, 260);
            this.btnRelatorios.Name = "btnRelatorios";
            this.btnRelatorios.Size = new Size(210, 50);
            this.btnRelatorios.TabIndex = 4;
            this.btnRelatorios.Text = "📊 Relatórios";
            this.btnRelatorios.TextAlign = ContentAlignment.MiddleLeft;
            this.btnRelatorios.UseVisualStyleBackColor = false;
            this.btnRelatorios.Click += (s, e) => tabControl1.SelectedTab = tabRelatorios;

            // Content Panel
            this.contentPanel.BackColor = Color.FromArgb(248, 249, 250);
            this.contentPanel.Controls.Add(this.tabControl1);
            this.contentPanel.Dock = DockStyle.Fill;
            this.contentPanel.Location = new Point(250, 0);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new Padding(20);
            this.contentPanel.Size = new Size(950, 700);
            this.contentPanel.TabIndex = 1;

            // Modern TabControl
            this.tabControl1.Appearance = TabAppearance.FlatButtons;
            this.tabControl1.Controls.Add(this.tabVenda);
            this.tabControl1.Controls.Add(this.tabProdutos);
            this.tabControl1.Controls.Add(this.tabRelatorios);
            this.tabControl1.Dock = DockStyle.Fill;
            this.tabControl1.ItemSize = new Size(0, 1);
            this.tabControl1.Location = new Point(20, 20);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new Size(910, 660);
            this.tabControl1.SizeMode = TabSizeMode.Fixed;
            this.tabControl1.TabIndex = 0;

            // ===== TAB VENDA =====
            this.tabVenda.BackColor = Color.White;
            this.tabVenda.Controls.Add(this.panelVendaBottom);
            this.tabVenda.Controls.Add(this.panelVendaGrid);
            this.tabVenda.Controls.Add(this.panelVendaTop);
            this.tabVenda.Location = new Point(4, 5);
            this.tabVenda.Name = "tabVenda";
            this.tabVenda.Padding = new Padding(20);
            this.tabVenda.Size = new Size(902, 651);
            this.tabVenda.TabIndex = 0;
            this.tabVenda.Text = "Venda";

            // Panel Venda Top
            this.panelVendaTop.BackColor = Color.White;
            this.panelVendaTop.Controls.Add(this.btnAdicionarProduto);
            this.panelVendaTop.Controls.Add(this.txtCodigoProduto);
            this.panelVendaTop.Controls.Add(this.lblCodigoProduto);
            this.panelVendaTop.Dock = DockStyle.Top;
            this.panelVendaTop.Location = new Point(20, 20);
            this.panelVendaTop.Name = "panelVendaTop";
            this.panelVendaTop.Size = new Size(862, 80);
            this.panelVendaTop.TabIndex = 0;

            this.lblCodigoProduto.AutoSize = true;
            this.lblCodigoProduto.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblCodigoProduto.ForeColor = Color.FromArgb(33, 37, 41);
            this.lblCodigoProduto.Location = new Point(0, 5);
            this.lblCodigoProduto.Name = "lblCodigoProduto";
            this.lblCodigoProduto.Size = new Size(140, 21);
            this.lblCodigoProduto.TabIndex = 0;
            this.lblCodigoProduto.Text = "Código do Produto";

            this.txtCodigoProduto.Font = new Font("Segoe UI", 12F);
            this.txtCodigoProduto.Location = new Point(0, 30);
            this.txtCodigoProduto.Name = "txtCodigoProduto";
            this.txtCodigoProduto.PlaceholderText = "Digite o código do produto";
            this.txtCodigoProduto.Size = new Size(300, 29);
            this.txtCodigoProduto.TabIndex = 1;
            this.txtCodigoProduto.KeyPress += TxtCodigoProduto_KeyPress;

            this.btnAdicionarProduto.BackColor = Color.FromArgb(40, 167, 69);
            this.btnAdicionarProduto.FlatAppearance.BorderSize = 0;
            this.btnAdicionarProduto.FlatStyle = FlatStyle.Flat;
            this.btnAdicionarProduto.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnAdicionarProduto.ForeColor = Color.White;
            this.btnAdicionarProduto.Location = new Point(320, 30);
            this.btnAdicionarProduto.Name = "btnAdicionarProduto";
            this.btnAdicionarProduto.Size = new Size(120, 35);
            this.btnAdicionarProduto.TabIndex = 2;
            this.btnAdicionarProduto.Text = "Adicionar";
            this.btnAdicionarProduto.UseVisualStyleBackColor = false;
            this.btnAdicionarProduto.Click += BtnAdicionarProduto_Click;

            // Panel Venda Grid
            this.panelVendaGrid.Controls.Add(this.dgvItensVenda);
            this.panelVendaGrid.Dock = DockStyle.Fill;
            this.panelVendaGrid.Location = new Point(20, 100);
            this.panelVendaGrid.Name = "panelVendaGrid";
            this.panelVendaGrid.Padding = new Padding(0, 10, 0, 0);
            this.panelVendaGrid.Size = new Size(862, 431);
            this.panelVendaGrid.TabIndex = 1;

            this.dgvItensVenda.AllowUserToAddRows = false;
            this.dgvItensVenda.BackgroundColor = Color.White;
            this.dgvItensVenda.BorderStyle = BorderStyle.None;
            this.dgvItensVenda.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 123, 255);
            this.dgvItensVenda.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvItensVenda.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.dgvItensVenda.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItensVenda.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            this.dgvItensVenda.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 123, 255, 50);
            this.dgvItensVenda.Dock = DockStyle.Fill;
            this.dgvItensVenda.GridColor = Color.FromArgb(222, 226, 230);
            this.dgvItensVenda.Location = new Point(0, 10);
            this.dgvItensVenda.Name = "dgvItensVenda";
            this.dgvItensVenda.ReadOnly = true;
            this.dgvItensVenda.RowHeadersVisible = false;
            this.dgvItensVenda.Size = new Size(862, 411);
            this.dgvItensVenda.TabIndex = 0;

            // Panel Venda Bottom
            this.panelVendaBottom.BackColor = Color.White;
            this.panelVendaBottom.Controls.Add(this.btnLimparVenda);
            this.panelVendaBottom.Controls.Add(this.btnFinalizarVenda);
            this.panelVendaBottom.Controls.Add(this.cmbFormaPagamento);
            this.panelVendaBottom.Controls.Add(this.lblFormaPagamento);
            this.panelVendaBottom.Controls.Add(this.lblTotal);
            this.panelVendaBottom.Dock = DockStyle.Bottom;
            this.panelVendaBottom.Location = new Point(20, 531);
            this.panelVendaBottom.Name = "panelVendaBottom";
            this.panelVendaBottom.Size = new Size(862, 100);
            this.panelVendaBottom.TabIndex = 2;

            this.lblTotal.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblTotal.ForeColor = Color.FromArgb(40, 167, 69);
            this.lblTotal.Location = new Point(0, 10);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new Size(300, 35);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "Total: R$ 0,00";

            this.lblFormaPagamento.AutoSize = true;
            this.lblFormaPagamento.Font = new Font("Segoe UI", 10F);
            this.lblFormaPagamento.ForeColor = Color.FromArgb(73, 80, 87);
            this.lblFormaPagamento.Location = new Point(0, 50);
            this.lblFormaPagamento.Name = "lblFormaPagamento";
            this.lblFormaPagamento.Size = new Size(124, 19);
            this.lblFormaPagamento.TabIndex = 1;
            this.lblFormaPagamento.Text = "Forma de Pagamento";

            this.cmbFormaPagamento.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFormaPagamento.Font = new Font("Segoe UI", 10F);
            this.cmbFormaPagamento.Items.AddRange(new object[] { "Dinheiro", "Cartão de Débito", "Cartão de Crédito", "PIX" });
            this.cmbFormaPagamento.Location = new Point(130, 47);
            this.cmbFormaPagamento.Name = "cmbFormaPagamento";
            this.cmbFormaPagamento.Size = new Size(170, 25);
            this.cmbFormaPagamento.TabIndex = 2;

            this.btnFinalizarVenda.BackColor = Color.FromArgb(0, 123, 255);
            this.btnFinalizarVenda.FlatAppearance.BorderSize = 0;
            this.btnFinalizarVenda.FlatStyle = FlatStyle.Flat;
            this.btnFinalizarVenda.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnFinalizarVenda.ForeColor = Color.White;
            this.btnFinalizarVenda.Location = new Point(650, 47);
            this.btnFinalizarVenda.Name = "btnFinalizarVenda";
            this.btnFinalizarVenda.Size = new Size(140, 40);
            this.btnFinalizarVenda.TabIndex = 3;
            this.btnFinalizarVenda.Text = "Finalizar Venda";
            this.btnFinalizarVenda.UseVisualStyleBackColor = false;
            this.btnFinalizarVenda.Click += BtnFinalizarVenda_Click;

            this.btnLimparVenda.BackColor = Color.FromArgb(108, 117, 125);
            this.btnLimparVenda.FlatAppearance.BorderSize = 0;
            this.btnLimparVenda.FlatStyle = FlatStyle.Flat;
            this.btnLimparVenda.Font = new Font("Segoe UI", 12F);
            this.btnLimparVenda.ForeColor = Color.White;
            this.btnLimparVenda.Location = new Point(500, 47);
            this.btnLimparVenda.Name = "btnLimparVenda";
            this.btnLimparVenda.Size = new Size(100, 40);
            this.btnLimparVenda.TabIndex = 4;
            this.btnLimparVenda.Text = "Limpar";
            this.btnLimparVenda.UseVisualStyleBackColor = false;
            this.btnLimparVenda.Click += BtnLimparVenda_Click;

            // ===== TAB PRODUTOS =====
            this.tabProdutos.BackColor = Color.White;
            this.tabProdutos.Controls.Add(this.panelProdutoGrid);
            this.tabProdutos.Controls.Add(this.panelProdutoForm);
            this.tabProdutos.Location = new Point(4, 5);
            this.tabProdutos.Name = "tabProdutos";
            this.tabProdutos.Padding = new Padding(20);
            this.tabProdutos.Size = new Size(902, 651);
            this.tabProdutos.TabIndex = 1;
            this.tabProdutos.Text = "Produtos";

            // Panel Produto Form
            this.panelProdutoForm.BackColor = Color.White;
            this.panelProdutoForm.Controls.Add(this.btnExcluirProduto);
            this.panelProdutoForm.Controls.Add(this.btnSalvarProduto);
            this.panelProdutoForm.Controls.Add(this.numEstoque);
            this.panelProdutoForm.Controls.Add(this.lblEstoque);
            this.panelProdutoForm.Controls.Add(this.numPrecoCusto);
            this.panelProdutoForm.Controls.Add(this.lblPrecoCusto);
            this.panelProdutoForm.Controls.Add(this.numPreco);
            this.panelProdutoForm.Controls.Add(this.lblPreco);
            this.panelProdutoForm.Controls.Add(this.txtCodigoCadastro);
            this.panelProdutoForm.Controls.Add(this.lblCodigoCadastro);
            this.panelProdutoForm.Controls.Add(this.txtNomeProduto);
            this.panelProdutoForm.Controls.Add(this.lblNomeProduto);
            this.panelProdutoForm.Dock = DockStyle.Top;
            this.panelProdutoForm.Location = new Point(20, 20);
            this.panelProdutoForm.Name = "panelProdutoForm";
            this.panelProdutoForm.Size = new Size(862, 120);
            this.panelProdutoForm.TabIndex = 0;

            // First row
            this.lblNomeProduto.AutoSize = true;
            this.lblNomeProduto.Font = new Font("Segoe UI", 10F);
            this.lblNomeProduto.ForeColor = Color.FromArgb(73, 80, 87);
            this.lblNomeProduto.Location = new Point(0, 5);
            this.lblNomeProduto.Name = "lblNomeProduto";
            this.lblNomeProduto.Size = new Size(104, 19);
            this.lblNomeProduto.TabIndex = 0;
            this.lblNomeProduto.Text = "Nome do Produto";

            this.txtNomeProduto.Font = new Font("Segoe UI", 10F);
            this.txtNomeProduto.Location = new Point(0, 25);
            this.txtNomeProduto.Name = "txtNomeProduto";
            this.txtNomeProduto.Size = new Size(250, 25);
            this.txtNomeProduto.TabIndex = 1;

            this.lblCodigoCadastro.AutoSize = true;
            this.lblCodigoCadastro.Font = new Font("Segoe UI", 10F);
            this.lblCodigoCadastro.ForeColor = Color.FromArgb(73, 80, 87);
            this.lblCodigoCadastro.Location = new Point(270, 5);
            this.lblCodigoCadastro.Name = "lblCodigoCadastro";
            this.lblCodigoCadastro.Size = new Size(52, 19);
            this.lblCodigoCadastro.TabIndex = 2;
            this.lblCodigoCadastro.Text = "Código";

            this.txtCodigoCadastro.Font = new Font("Segoe UI", 10F);
            this.txtCodigoCadastro.Location = new Point(270, 25);
            this.txtCodigoCadastro.Name = "txtCodigoCadastro";
            this.txtCodigoCadastro.Size = new Size(120, 25);
            this.txtCodigoCadastro.TabIndex = 3;

            // Second row
            this.lblPreco.AutoSize = true;
            this.lblPreco.Font = new Font("Segoe UI", 10F);
            this.lblPreco.ForeColor = Color.FromArgb(73, 80, 87);
            this.lblPreco.Location = new Point(0, 60);
            this.lblPreco.Name = "lblPreco";
            this.lblPreco.Size = new Size(40, 19);
            this.lblPreco.TabIndex = 4;
            this.lblPreco.Text = "Preço";

            this.numPreco.DecimalPlaces = 2;
            this.numPreco.Font = new Font("Segoe UI", 10F);
            this.numPreco.Location = new Point(0, 80);
            this.numPreco.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            this.numPreco.Name = "numPreco";
            this.numPreco.Size = new Size(100, 25);
            this.numPreco.TabIndex = 5;

            this.lblPrecoCusto.AutoSize = true;
            this.lblPrecoCusto.Font = new Font("Segoe UI", 10F);
            this.lblPrecoCusto.ForeColor = Color.FromArgb(73, 80, 87);
            this.lblPrecoCusto.Location = new Point(120, 60);
            this.lblPrecoCusto.Name = "lblPrecoCusto";
            this.lblPrecoCusto.Size = new Size(86, 19);
            this.lblPrecoCusto.TabIndex = 6;
            this.lblPrecoCusto.Text = "Preço de Custo";

            this.numPrecoCusto.DecimalPlaces = 2;
            this.numPrecoCusto.Font = new Font("Segoe UI", 10F);
            this.numPrecoCusto.Location = new Point(120, 80);
            this.numPrecoCusto.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            this.numPrecoCusto.Name = "numPrecoCusto";
            this.numPrecoCusto.Size = new Size(100, 25);
            this.numPrecoCusto.TabIndex = 7;

            this.lblEstoque.AutoSize = true;
            this.lblEstoque.Font = new Font("Segoe UI", 10F);
            this.lblEstoque.ForeColor = Color.FromArgb(73, 80, 87);
            this.lblEstoque.Location = new Point(240, 60);
            this.lblEstoque.Name = "lblEstoque";
            this.lblEstoque.Size = new Size(52, 19);
            this.lblEstoque.TabIndex = 8;
            this.lblEstoque.Text = "Estoque";

            this.numEstoque.Font = new Font("Segoe UI", 10F);
            this.numEstoque.Location = new Point(240, 80);
            this.numEstoque.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            this.numEstoque.Name = "numEstoque";
            this.numEstoque.Size = new Size(80, 25);
            this.numEstoque.TabIndex = 9;

            // Buttons
            this.btnSalvarProduto.BackColor = Color.FromArgb(40, 167, 69);
            this.btnSalvarProduto.FlatAppearance.BorderSize = 0;
            this.btnSalvarProduto.FlatStyle = FlatStyle.Flat;
            this.btnSalvarProduto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSalvarProduto.ForeColor = Color.White;
            this.btnSalvarProduto.Location = new Point(650, 80);
            this.btnSalvarProduto.Name = "btnSalvarProduto";
            this.btnSalvarProduto.Size = new Size(100, 35);
            this.btnSalvarProduto.TabIndex = 10;
            this.btnSalvarProduto.Text = "Salvar";
            this.btnSalvarProduto.UseVisualStyleBackColor = false;
            this.btnSalvarProduto.Click += BtnSalvarProduto_Click;

            this.btnExcluirProduto.BackColor = Color.FromArgb(220, 53, 69);
            this.btnExcluirProduto.FlatAppearance.BorderSize = 0;
            this.btnExcluirProduto.FlatStyle = FlatStyle.Flat;
            this.btnExcluirProduto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnExcluirProduto.ForeColor = Color.White;
            this.btnExcluirProduto.Location = new Point(762, 80);
            this.btnExcluirProduto.Name = "btnExcluirProduto";
            this.btnExcluirProduto.Size = new Size(100, 35);
            this.btnExcluirProduto.TabIndex = 11;
            this.btnExcluirProduto.Text = "Excluir";
            this.btnExcluirProduto.UseVisualStyleBackColor = false;
            this.btnExcluirProduto.Click += BtnExcluirProduto_Click;

            // Panel Produto Grid
            this.panelProdutoGrid.Controls.Add(this.dgvProdutos);
            this.panelProdutoGrid.Dock = DockStyle.Fill;
            this.panelProdutoGrid.Location = new Point(20, 140);
            this.panelProdutoGrid.Name = "panelProdutoGrid";
            this.panelProdutoGrid.Padding = new Padding(0, 10, 0, 0);
            this.panelProdutoGrid.Size = new Size(862, 491);
            this.panelProdutoGrid.TabIndex = 1;

            this.dgvProdutos.AllowUserToAddRows = false;
            this.dgvProdutos.BackgroundColor = Color.White;
            this.dgvProdutos.BorderStyle = BorderStyle.None;
            this.dgvProdutos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 123, 255);
            this.dgvProdutos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvProdutos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.dgvProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProdutos.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            this.dgvProdutos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 123, 255, 50);
            this.dgvProdutos.Dock = DockStyle.Fill;
            this.dgvProdutos.GridColor = Color.FromArgb(222, 226, 230);
            this.dgvProdutos.Location = new Point(0, 10);
            this.dgvProdutos.Name = "dgvProdutos";
            this.dgvProdutos.ReadOnly = true;
            this.dgvProdutos.RowHeadersVisible = false;
            this.dgvProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvProdutos.Size = new Size(862, 471);
            this.dgvProdutos.TabIndex = 0;
            this.dgvProdutos.SelectionChanged += DgvProdutos_SelectionChanged;

            // ===== TAB RELATÓRIOS =====
            this.tabRelatorios.BackColor = Color.White;
            this.tabRelatorios.Controls.Add(this.panelRelatorioGrid);
            this.tabRelatorios.Controls.Add(this.panelRelatorioForm);
            this.tabRelatorios.Location = new Point(4, 5);
            this.tabRelatorios.Name = "tabRelatorios";
            this.tabRelatorios.Padding = new Padding(20);
            this.tabRelatorios.Size = new Size(902, 651);
            this.tabRelatorios.TabIndex = 2;
            this.tabRelatorios.Text = "Relatórios";

            // Panel Relatório Form
            this.panelRelatorioForm.BackColor = Color.White;
            this.panelRelatorioForm.Controls.Add(this.lblLucroTotal);
            this.panelRelatorioForm.Controls.Add(this.btnGerarRelatorio);
            this.panelRelatorioForm.Controls.Add(this.dtpDataFim);
            this.panelRelatorioForm.Controls.Add(this.lblDataFim);
            this.panelRelatorioForm.Controls.Add(this.dtpDataInicio);
            this.panelRelatorioForm.Controls.Add(this.lblDataInicio);
            this.panelRelatorioForm.Dock = DockStyle.Top;
            this.panelRelatorioForm.Location = new Point(20, 20);
            this.panelRelatorioForm.Name = "panelRelatorioForm";
            this.panelRelatorioForm.Size = new Size(862, 100);
            this.panelRelatorioForm.TabIndex = 0;

            this.lblDataInicio.AutoSize = true;
            this.lblDataInicio.Font = new Font("Segoe UI", 10F);
            this.lblDataInicio.ForeColor = Color.FromArgb(73, 80, 87);
            this.lblDataInicio.Location = new Point(0, 5);
            this.lblDataInicio.Name = "lblDataInicio";
            this.lblDataInicio.Size = new Size(74, 19);
            this.lblDataInicio.TabIndex = 0;
            this.lblDataInicio.Text = "Data Início";

            this.dtpDataInicio.Font = new Font("Segoe UI", 10F);
            this.dtpDataInicio.Format = DateTimePickerFormat.Short;
            this.dtpDataInicio.Location = new Point(0, 25);
            this.dtpDataInicio.Name = "dtpDataInicio";
            this.dtpDataInicio.Size = new Size(120, 25);
            this.dtpDataInicio.TabIndex = 1;

            this.lblDataFim.AutoSize = true;
            this.lblDataFim.Font = new Font("Segoe UI", 10F);
            this.lblDataFim.ForeColor = Color.FromArgb(73, 80, 87);
            this.lblDataFim.Location = new Point(140, 5);
            this.lblDataFim.Name = "lblDataFim";
            this.lblDataFim.Size = new Size(63, 19);
            this.lblDataFim.TabIndex = 2;
            this.lblDataFim.Text = "Data Fim";

            this.dtpDataFim.Font = new Font("Segoe UI", 10F);
            this.dtpDataFim.Format = DateTimePickerFormat.Short;
            this.dtpDataFim.Location = new Point(140, 25);
            this.dtpDataFim.Name = "dtpDataFim";
            this.dtpDataFim.Size = new Size(120, 25);
            this.dtpDataFim.TabIndex = 3;

            this.btnGerarRelatorio.BackColor = Color.FromArgb(0, 123, 255);
            this.btnGerarRelatorio.FlatAppearance.BorderSize = 0;
            this.btnGerarRelatorio.FlatStyle = FlatStyle.Flat;
            this.btnGerarRelatorio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnGerarRelatorio.ForeColor = Color.White;
            this.btnGerarRelatorio.Location = new Point(280, 25);
            this.btnGerarRelatorio.Name = "btnGerarRelatorio";
            this.btnGerarRelatorio.Size = new Size(130, 35);
            this.btnGerarRelatorio.TabIndex = 4;
            this.btnGerarRelatorio.Text = "Gerar Relatório";
            this.btnGerarRelatorio.UseVisualStyleBackColor = false;
            this.btnGerarRelatorio.Click += BtnGerarRelatorio_Click;

            this.lblLucroTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblLucroTotal.ForeColor = Color.FromArgb(40, 167, 69);
            this.lblLucroTotal.Location = new Point(0, 65);
            this.lblLucroTotal.Name = "lblLucroTotal";
            this.lblLucroTotal.Size = new Size(400, 30);
            this.lblLucroTotal.TabIndex = 5;
            this.lblLucroTotal.Text = "Lucro Total: R$ 0,00";

            // Panel Relatório Grid
            this.panelRelatorioGrid.Controls.Add(this.dgvRelatorio);
            this.panelRelatorioGrid.Dock = DockStyle.Fill;
            this.panelRelatorioGrid.Location = new Point(20, 120);
            this.panelRelatorioGrid.Name = "panelRelatorioGrid";
            this.panelRelatorioGrid.Padding = new Padding(0, 10, 0, 0);
            this.panelRelatorioGrid.Size = new Size(862, 511);
            this.panelRelatorioGrid.TabIndex = 1;

            this.dgvRelatorio.AllowUserToAddRows = false;
            this.dgvRelatorio.BackgroundColor = Color.White;
            this.dgvRelatorio.BorderStyle = BorderStyle.None;
            this.dgvRelatorio.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 123, 255);
            this.dgvRelatorio.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvRelatorio.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.dgvRelatorio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRelatorio.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            this.dgvRelatorio.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 123, 255, 50);
            this.dgvRelatorio.Dock = DockStyle.Fill;
            this.dgvRelatorio.GridColor = Color.FromArgb(222, 226, 230);
            this.dgvRelatorio.Location = new Point(0, 10);
            this.dgvRelatorio.Name = "dgvRelatorio";
            this.dgvRelatorio.ReadOnly = true;
            this.dgvRelatorio.RowHeadersVisible = false;
            this.dgvRelatorio.Size = new Size(862, 491);
            this.dgvRelatorio.TabIndex = 0;

            // Form1
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(248, 249, 250);
            this.ClientSize = new Size(1200, 700);
            this.Controls.Add(this.mainPanel);
            this.Font = new Font("Segoe UI", 9F);
            this.MinimumSize = new Size(1000, 600);
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "SuperMarket - Sistema de Caixa";
            this.WindowState = FormWindowState.Maximized;
            this.Load += Form1_Load;

            // Resume layouts
            this.mainPanel.ResumeLayout(false);
            this.sidebarPanel.ResumeLayout(false);
            this.sidebarPanel.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabVenda.ResumeLayout(false);
            this.tabProdutos.ResumeLayout(false);
            this.tabRelatorios.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItensVenda)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProdutos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRelatorio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPreco)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecoCusto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEstoque)).EndInit();
            this.panelVendaTop.ResumeLayout(false);
            this.panelVendaTop.PerformLayout();
            this.panelVendaGrid.ResumeLayout(false);
            this.panelVendaBottom.ResumeLayout(false);
            this.panelVendaBottom.PerformLayout();
            this.panelProdutoForm.ResumeLayout(false);
            this.panelProdutoForm.PerformLayout();
            this.panelProdutoGrid.ResumeLayout(false);
            this.panelProdutoGrid.PerformLayout();
            this.panelRelatorioForm.ResumeLayout(false);
            this.panelRelatorioForm.PerformLayout();
            this.panelRelatorioGrid.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}

