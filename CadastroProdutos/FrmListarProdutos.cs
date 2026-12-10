using CadastroProdutos.Backend.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CadastroProdutos
{
    public partial class FrmListarProdutos : Form
    {
        public FrmListarProdutos()
        {
            InitializeComponent();
        }

        private void FrmListarProdutos_Load(object sender, EventArgs e)
        {
            List<Produto> produtos = Produto.ListarProdutos();

            if (produtos == null || produtos.Count == 0)
            {
                MessageBox.Show("Nenhum produto cadastrado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Preencher o dataGridView como dados do banco de dados;'
            dgvListarProdutos.DataSource = produtos;

            // Alterar nome das colunas
            if (dgvListarProdutos.Columns.Contains("Id"))
            {
                dgvListarProdutos.Columns["Id"].HeaderText = "Código";
            }

            dgvListarProdutos.Columns["Nome"].HeaderText = "Produto";
            dgvListarProdutos.Columns["NomeCategoria"].HeaderText = "Categoria";
            dgvListarProdutos.Columns["Preco"].HeaderText = "Preço";
            dgvListarProdutos.Columns["Quantidade"].HeaderText = "Estoque";
            dgvListarProdutos.Columns["Ativo"].HeaderText = "Diponível";

            // Ocultar colunas que não são necessárias
            dgvListarProdutos.Columns["ImagemUrl"].Visible = false;
            dgvListarProdutos.Columns["ImagemBlob"].Visible = false;
            dgvListarProdutos.Columns["ImagemServidor"].Visible = false;
            dgvListarProdutos.Columns["IdCategoria"].Visible = false;

            // Definir ordem das colunas
            dgvListarProdutos.Columns["Id"].DisplayIndex = 0;

            // Ajustar largura das colunas (Automático)
            dgvListarProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ajustar a largura das colunas (Na mão)
            dgvListarProdutos.Columns["Id"].Width = 50;
            dgvListarProdutos.Columns["Nome"].Width = 150;

            dgvListarProdutos.Columns["Preco"].Width = 50;
            dgvListarProdutos.Columns["Ativo"].Width = 20;
            dgvListarProdutos.Columns["Quantidade"].Width = 60;


        }

    }
}
