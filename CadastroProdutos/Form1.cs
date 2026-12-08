using CadastroProdutos.Backend.Model;
using System.Globalization;

namespace CadastroProdutos
{
    public partial class Form1 : Form
    {

        // Guarda o caminho da imagem escolhida (vazio = nenhuma imagem)
        private string caminhoImagem = string.Empty;

        public Form1()
        {
            InitializeComponent();
            picImagemProduto.Click += btnSelecionarArquivo_Click;
        }

        private void btnSelecionarArquivo_Click(object? sender, EventArgs e)
        {

            // Configuração da caixa de diálogo (OpenFileDialog)
            fDialogImgProduto.InitialDirectory = "C:\\";
            fDialogImgProduto.Title = "Selecione a imagem";
            fDialogImgProduto.FileName = "";
            fDialogImgProduto.Filter = "Arquivos de Imagem (*.jpg;*.jpeg;*.png)|*jpg;*.jpeg;*.png";

            fDialogImgProduto.ShowDialog();

            if (fDialogImgProduto.FileName != "")
            {
                // Obtem o caminho da imagem
                string caminhoArquivo = fDialogImgProduto.FileName;

                // Adiciona a imagagem no pictureBox
                picImagemProduto.Image = System.Drawing.Image.FromFile(caminhoArquivo);
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbCategoriaProduto.DataSource = Categoria.ListarCategorias();
            // O que a combobox vai exibir
            cmbCategoriaProduto.DisplayMember = "Nome";
            cmbCategoriaProduto.ValueMember = "Id";
            cmbCategoriaProduto.SelectedIndex = -1;
            rbAtivado.Enable = true;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            // Validar campos obrigatórios

            string  nomeProduto = txtNomeProduto.Text;
            int     categoriaId = Convert.ToInt32(cmbCategoriaProduto.SelectedValue);
            decimal preco = Convert.ToDecimal(txtPrecoProduto.Text);
            int     quantidade = Convert.ToInt32(txtQuantidadeProduto.Text);

            // Recuperando o radioButton Selecionado método HARD:
            bool situacao = rbAtivado.Checked;

            // Recuperando bytes da imagem
            byte[] imagemBlob = File.ReadAllBytes(fDialogImgProduto.FileName);

            //Recuperando URL da imagem
            string strImagem = fDialogImgProduto.FileName;

            Produto novoProduto = new Produto(nomeProduto, categoriaId, preco, quantidade, situacao, strImagem, imagemBlob, "");

            if (Produto.CadastrarProduto(novoProduto) > 0)
            {
                MessageBox.Show("Produto cadastrado com sucesso!", "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
            }
            else
            {
                MessageBox.Show("Erro ao cadastrar o produto.", "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }










        private void LimparCampos()
        {
            txtNomeProduto.Clear();
            cmbCategoriaProduto.SelectedIndex = -1;
            txtPrecoProduto.Clear();
            txtQuantidadeProduto.Clear();
            rbAtivado.Checked = false;
            rbDesativado.Checked = false;
            picImagemProduto.Image = null;
            caminhoImagem = string.Empty;
        }


        //private bool ValidarCampos(out decimal preco, out int quantidade)
        //{
        //    preco = 0;
        //    quantidade = 0;

        //    // Nome
        //    if (string.IsNullOrWhiteSpace(txtNomeProduto.Text))
        //        return Invalido("Informe o nome do produto.", txtNomeProduto);

        //    // Categoria
        //    if (cmbCategoriaProduto.SelectedIndex < 0 || cmbCategoriaProduto.SelectedValue == null)
        //        return Invalido("Selecione uma categoria.", cmbCategoriaProduto);

        //    if (preco <= 0)
        //        return Invalido("O preço deve ser maior que zero.", txtPrecoProduto);

        //    if (preco > 99999999.99m) // limite do DECIMAL(10,2)
        //        return Invalido("O preço informado é muito alto.", txtPrecoProduto);

        //    if (quantidade < 0)
        //        return Invalido("A quantidade não pode ser negativa.", txtQuantidadeProduto);

        //    // Situação
        //    if (!rbAtivado.Checked && !rbDesativado.Checked)
        //        return Invalido("Selecione a situação (Ativado ou Desativado).", rbAtivado);

        //    // Imagem
        //    if (picImagemProduto.Image == null || string.IsNullOrEmpty(caminhoImagem))
        //        return Invalido("Selecione uma imagem para o produto.", picImagemProduto);

        //    return true;
        //}

        //private bool Invalido(string mensagem, Control campo)
        //{
        //    MessageBox.Show(mensagem, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //    campo.Focus();
        //    return false;
        //}
    }
}

