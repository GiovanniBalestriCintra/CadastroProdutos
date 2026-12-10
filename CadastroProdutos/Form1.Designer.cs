namespace CadastroProdutos
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            lblNomeProduto = new Label();
            lblImagem = new Label();
            lblcategoria = new Label();
            gpbSituacao = new GroupBox();
            rbDesativado = new ReaLTaiizor.Controls.HopeRadioButton();
            rbAtivado = new ReaLTaiizor.Controls.HopeRadioButton();
            lblPreco = new Label();
            lblquantidade = new Label();
            btnSalvar = new ReaLTaiizor.Controls.HopeRoundButton();
            btnSelecionarArquivo = new ReaLTaiizor.Controls.HopeRoundButton();
            fDialogImgProduto = new OpenFileDialog();
            parrotExtendedFileSystemWatcher1 = new ReaLTaiizor.Controls.ParrotExtendedFileSystemWatcher();
            txtQuantidadeProduto = new TextBox();
            txtPrecoProduto = new TextBox();
            txtNomeProduto = new TextBox();
            picImagemProduto = new ReaLTaiizor.Controls.HopePictureBox();
            cmbCategoriaProduto = new ComboBox();
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            listaDeProdutosToolStripMenuItem = new ToolStripMenuItem();
            gpbSituacao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picImagemProduto).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblNomeProduto
            // 
            lblNomeProduto.AutoSize = true;
            lblNomeProduto.Location = new Point(25, 42);
            lblNomeProduto.Name = "lblNomeProduto";
            lblNomeProduto.Size = new Size(106, 15);
            lblNomeProduto.TabIndex = 0;
            lblNomeProduto.Text = "Nome do Produto:";
            // 
            // lblImagem
            // 
            lblImagem.AutoSize = true;
            lblImagem.Location = new Point(654, 33);
            lblImagem.Name = "lblImagem";
            lblImagem.Size = new Size(51, 15);
            lblImagem.TabIndex = 2;
            lblImagem.Text = "Imagem";
            // 
            // lblcategoria
            // 
            lblcategoria.AutoSize = true;
            lblcategoria.Location = new Point(25, 101);
            lblcategoria.Name = "lblcategoria";
            lblcategoria.Size = new Size(61, 15);
            lblcategoria.TabIndex = 0;
            lblcategoria.Text = "Categoria:";
            // 
            // gpbSituacao
            // 
            gpbSituacao.Controls.Add(rbDesativado);
            gpbSituacao.Controls.Add(rbAtivado);
            gpbSituacao.Location = new Point(308, 51);
            gpbSituacao.Name = "gpbSituacao";
            gpbSituacao.Size = new Size(200, 48);
            gpbSituacao.TabIndex = 4;
            gpbSituacao.TabStop = false;
            gpbSituacao.Text = "Situação";
            // 
            // rbDesativado
            // 
            rbDesativado.AutoSize = true;
            rbDesativado.CheckedColor = Color.FromArgb(64, 158, 255);
            rbDesativado.DisabledColor = Color.FromArgb(196, 198, 202);
            rbDesativado.DisabledStringColor = Color.FromArgb(186, 187, 189);
            rbDesativado.Enable = true;
            rbDesativado.EnabledCheckedColor = Color.FromArgb(64, 158, 255);
            rbDesativado.EnabledStringColor = Color.FromArgb(146, 146, 146);
            rbDesativado.EnabledUncheckedColor = Color.FromArgb(156, 158, 161);
            rbDesativado.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbDesativado.ForeColor = Color.Black;
            rbDesativado.Location = new Point(96, 22);
            rbDesativado.Name = "rbDesativado";
            rbDesativado.Size = new Size(98, 20);
            rbDesativado.TabIndex = 6;
            rbDesativado.TabStop = true;
            rbDesativado.Text = "Desativado";
            rbDesativado.UseVisualStyleBackColor = true;
            // 
            // rbAtivado
            // 
            rbAtivado.AutoSize = true;
            rbAtivado.CheckedColor = Color.FromArgb(64, 158, 255);
            rbAtivado.DisabledColor = Color.FromArgb(196, 198, 202);
            rbAtivado.DisabledStringColor = Color.FromArgb(186, 187, 189);
            rbAtivado.Enable = true;
            rbAtivado.EnabledCheckedColor = Color.FromArgb(64, 158, 255);
            rbAtivado.EnabledStringColor = Color.FromArgb(146, 146, 146);
            rbAtivado.EnabledUncheckedColor = Color.FromArgb(156, 158, 161);
            rbAtivado.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbAtivado.ForeColor = Color.Black;
            rbAtivado.Location = new Point(6, 22);
            rbAtivado.Name = "rbAtivado";
            rbAtivado.Size = new Size(77, 20);
            rbAtivado.TabIndex = 6;
            rbAtivado.TabStop = true;
            rbAtivado.Text = "Ativado";
            rbAtivado.UseVisualStyleBackColor = true;
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Location = new Point(25, 165);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(40, 15);
            lblPreco.TabIndex = 0;
            lblPreco.Text = "Preço:";
            // 
            // lblquantidade
            // 
            lblquantidade.AutoSize = true;
            lblquantidade.Location = new Point(308, 165);
            lblquantidade.Name = "lblquantidade";
            lblquantidade.Size = new Size(72, 15);
            lblquantidade.TabIndex = 0;
            lblquantidade.Text = "Quantidade:";
            // 
            // btnSalvar
            // 
            btnSalvar.BorderColor = Color.FromArgb(220, 223, 230);
            btnSalvar.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnSalvar.DangerColor = Color.FromArgb(245, 108, 108);
            btnSalvar.DefaultColor = Color.FromArgb(255, 255, 255);
            btnSalvar.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalvar.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnSalvar.InfoColor = Color.FromArgb(144, 147, 153);
            btnSalvar.Location = new Point(25, 291);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.PrimaryColor = Color.DodgerBlue;
            btnSalvar.Size = new Size(144, 26);
            btnSalvar.SuccessColor = Color.FromArgb(103, 194, 58);
            btnSalvar.TabIndex = 5;
            btnSalvar.Text = "Salvar";
            btnSalvar.TextColor = Color.White;
            btnSalvar.WarningColor = Color.FromArgb(230, 162, 60);
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnSelecionarArquivo
            // 
            btnSelecionarArquivo.BorderColor = Color.FromArgb(220, 223, 230);
            btnSelecionarArquivo.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnSelecionarArquivo.DangerColor = Color.FromArgb(245, 108, 108);
            btnSelecionarArquivo.DefaultColor = Color.FromArgb(255, 255, 255);
            btnSelecionarArquivo.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSelecionarArquivo.HoverTextColor = Color.White;
            btnSelecionarArquivo.InfoColor = Color.FromArgb(144, 147, 153);
            btnSelecionarArquivo.Location = new Point(570, 211);
            btnSelecionarArquivo.Name = "btnSelecionarArquivo";
            btnSelecionarArquivo.PrimaryColor = Color.DodgerBlue;
            btnSelecionarArquivo.Size = new Size(218, 26);
            btnSelecionarArquivo.SuccessColor = Color.FromArgb(103, 194, 58);
            btnSelecionarArquivo.TabIndex = 5;
            btnSelecionarArquivo.Text = "Selecionar";
            btnSelecionarArquivo.TextColor = Color.White;
            btnSelecionarArquivo.WarningColor = Color.FromArgb(230, 162, 60);
            btnSelecionarArquivo.Click += btnSelecionarArquivo_Click;
            // 
            // fDialogImgProduto
            // 
            fDialogImgProduto.FileName = "openFileDialog1";
            // 
            // parrotExtendedFileSystemWatcher1
            // 
            parrotExtendedFileSystemWatcher1.Filters = "*";
            parrotExtendedFileSystemWatcher1.OutputControl = null;
            parrotExtendedFileSystemWatcher1.SlimOutput = true;
            parrotExtendedFileSystemWatcher1.UpdateOn = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.Attributes | NotifyFilters.Size | NotifyFilters.LastWrite | NotifyFilters.LastAccess | NotifyFilters.CreationTime | NotifyFilters.Security;
            parrotExtendedFileSystemWatcher1.WatchPath = "";
            parrotExtendedFileSystemWatcher1.WatchSubdirectories = true;
            // 
            // txtQuantidadeProduto
            // 
            txtQuantidadeProduto.Location = new Point(308, 183);
            txtQuantidadeProduto.Name = "txtQuantidadeProduto";
            txtQuantidadeProduto.Size = new Size(234, 23);
            txtQuantidadeProduto.TabIndex = 1;
            txtQuantidadeProduto.Text = "0";
            // 
            // txtPrecoProduto
            // 
            txtPrecoProduto.Location = new Point(25, 183);
            txtPrecoProduto.Name = "txtPrecoProduto";
            txtPrecoProduto.Size = new Size(234, 23);
            txtPrecoProduto.TabIndex = 1;
            txtPrecoProduto.Text = "0";
            // 
            // txtNomeProduto
            // 
            txtNomeProduto.Location = new Point(25, 60);
            txtNomeProduto.Name = "txtNomeProduto";
            txtNomeProduto.Size = new Size(234, 23);
            txtNomeProduto.TabIndex = 1;
            // 
            // picImagemProduto
            // 
            picImagemProduto.BackColor = Color.FromArgb(192, 196, 204);
            picImagemProduto.Location = new Point(570, 51);
            picImagemProduto.Name = "picImagemProduto";
            picImagemProduto.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            picImagemProduto.Size = new Size(218, 154);
            picImagemProduto.SizeMode = PictureBoxSizeMode.Zoom;
            picImagemProduto.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            picImagemProduto.TabIndex = 6;
            picImagemProduto.TabStop = false;
            picImagemProduto.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // cmbCategoriaProduto
            // 
            cmbCategoriaProduto.FormattingEnabled = true;
            cmbCategoriaProduto.Location = new Point(25, 119);
            cmbCategoriaProduto.Name = "cmbCategoriaProduto";
            cmbCategoriaProduto.Size = new Size(174, 23);
            cmbCategoriaProduto.TabIndex = 7;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 8;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            menuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { listaDeProdutosToolStripMenuItem });
            menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            menuToolStripMenuItem.Size = new Size(50, 20);
            menuToolStripMenuItem.Text = "Menu";
            // 
            // listaDeProdutosToolStripMenuItem
            // 
            listaDeProdutosToolStripMenuItem.Name = "listaDeProdutosToolStripMenuItem";
            listaDeProdutosToolStripMenuItem.Size = new Size(165, 22);
            listaDeProdutosToolStripMenuItem.Text = "Lista de Produtos";
            listaDeProdutosToolStripMenuItem.Click += listaDeProdutosToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(800, 329);
            Controls.Add(cmbCategoriaProduto);
            Controls.Add(picImagemProduto);
            Controls.Add(btnSelecionarArquivo);
            Controls.Add(btnSalvar);
            Controls.Add(gpbSituacao);
            Controls.Add(lblImagem);
            Controls.Add(txtQuantidadeProduto);
            Controls.Add(txtPrecoProduto);
            Controls.Add(txtNomeProduto);
            Controls.Add(lblquantidade);
            Controls.Add(lblPreco);
            Controls.Add(lblcategoria);
            Controls.Add(lblNomeProduto);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            gpbSituacao.ResumeLayout(false);
            gpbSituacao.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picImagemProduto).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNomeProduto;
        private Label lblImagem;
        private Label lblcategoria;
        private GroupBox gpbSituacao;
        private Label lblPreco;
        private Label lblquantidade;
        private ReaLTaiizor.Controls.HopeRoundButton btnSalvar;
        private ReaLTaiizor.Controls.HopeRoundButton btnSelecionarArquivo;
        private ReaLTaiizor.Controls.HopeRadioButton rbAtivado;
        private ReaLTaiizor.Controls.HopeRadioButton rbDesativado;
        private OpenFileDialog fDialogImgProduto;
        private ReaLTaiizor.Controls.ParrotExtendedFileSystemWatcher parrotExtendedFileSystemWatcher1;
        private TextBox txtQuantidadeProduto;
        private TextBox txtPrecoProduto;
        private TextBox txtNomeProduto;
        private ReaLTaiizor.Controls.HopePictureBox picImagemProduto;
        private ComboBox cmbCategoriaProduto;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem listaDeProdutosToolStripMenuItem;
    }
}
