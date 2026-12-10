namespace CadastroProdutos
{
    partial class FrmListarProdutos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvListarProdutos = new DataGridView();
            hopeContextMenuStrip1 = new ReaLTaiizor.Controls.HopeContextMenuStrip();
            ((System.ComponentModel.ISupportInitialize)dgvListarProdutos).BeginInit();
            SuspendLayout();
            // 
            // dgvListarProdutos
            // 
            dgvListarProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListarProdutos.Dock = DockStyle.Bottom;
            dgvListarProdutos.Location = new Point(0, 172);
            dgvListarProdutos.Name = "dgvListarProdutos";
            dgvListarProdutos.Size = new Size(800, 278);
            dgvListarProdutos.TabIndex = 0;
            // 
            // hopeContextMenuStrip1
            // 
            hopeContextMenuStrip1.BackColor = Color.White;
            hopeContextMenuStrip1.ForeColor = Color.FromArgb(48, 49, 51);
            hopeContextMenuStrip1.Name = "hopeContextMenuStrip1";
            hopeContextMenuStrip1.Size = new Size(61, 4);
            // 
            // FrmListarProdutos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvListarProdutos);
            Name = "FrmListarProdutos";
            Text = "FrmListarProdutos";
            Load += FrmListarProdutos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvListarProdutos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvListarProdutos;
        private ReaLTaiizor.Controls.HopeContextMenuStrip hopeContextMenuStrip1;
    }
}