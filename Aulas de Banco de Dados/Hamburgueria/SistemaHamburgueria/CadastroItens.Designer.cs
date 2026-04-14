namespace SistemaHamburgueria
{
    partial class CadastroItens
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
            TxtPreco = new TextBox();
            txtNomeProduto = new TextBox();
            btnSalvar = new Button();
            btnfazerpedido = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // TxtPreco
            // 
            TxtPreco.Location = new Point(334, 123);
            TxtPreco.Name = "TxtPreco";
            TxtPreco.PlaceholderText = "Preço";
            TxtPreco.Size = new Size(216, 23);
            TxtPreco.TabIndex = 0;
            // 
            // txtNomeProduto
            // 
            txtNomeProduto.Location = new Point(84, 123);
            txtNomeProduto.Name = "txtNomeProduto";
            txtNomeProduto.PlaceholderText = "Nome Produto";
            txtNomeProduto.Size = new Size(216, 23);
            txtNomeProduto.TabIndex = 1;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(264, 168);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(89, 26);
            btnSalvar.TabIndex = 2;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnfazerpedido
            // 
            btnfazerpedido.Location = new Point(264, 217);
            btnfazerpedido.Name = "btnfazerpedido";
            btnfazerpedido.Size = new Size(89, 26);
            btnfazerpedido.TabIndex = 3;
            btnfazerpedido.Text = "Fazer Pedido";
            btnfazerpedido.UseVisualStyleBackColor = true;
            btnfazerpedido.Click += btnfazerpedido_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Broadway", 26.25F, FontStyle.Bold);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(145, 43);
            label1.Name = "label1";
            label1.Size = new Size(330, 40);
            label1.TabIndex = 4;
            label1.Text = "Cadastrar Itens";
            // 
            // CadastroItens
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(612, 320);
            Controls.Add(label1);
            Controls.Add(btnfazerpedido);
            Controls.Add(btnSalvar);
            Controls.Add(txtNomeProduto);
            Controls.Add(TxtPreco);
            Name = "CadastroItens";
            Text = "CadastroItens";
            Load += CadastroItens_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TxtPreco;
        private TextBox txtNomeProduto;
        private Button btnSalvar;
        private Button btnfazerpedido;
        private Label label1;
    }
}