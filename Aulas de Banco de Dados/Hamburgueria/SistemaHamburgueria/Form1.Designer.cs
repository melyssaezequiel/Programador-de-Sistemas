namespace SistemaHamburgueria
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
            components = new System.ComponentModel.Container();
            dgvClientes = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            txtCPF = new TextBox();
            txtNome = new TextBox();
            label1 = new Label();
            btnSalvar = new Button();
            btnFazerPedido = new Button();
            btnCadastrarItens = new Button();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // dgvClientes
            // 
            dgvClientes.BackgroundColor = SystemColors.ControlLightLight;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.GridColor = SystemColors.InfoText;
            dgvClientes.Location = new Point(41, 148);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Size = new Size(532, 182);
            dgvClientes.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // txtCPF
            // 
            txtCPF.Location = new Point(326, 102);
            txtCPF.Name = "txtCPF";
            txtCPF.PlaceholderText = "CPF";
            txtCPF.Size = new Size(247, 23);
            txtCPF.TabIndex = 2;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(41, 102);
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Nome";
            txtNome.Size = new Size(238, 23);
            txtNome.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Broadway", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(197, 24);
            label1.Name = "label1";
            label1.Size = new Size(229, 40);
            label1.TabIndex = 4;
            label1.Text = "CADASTRO";
            // 
            // btnSalvar
            // 
            btnSalvar.FlatStyle = FlatStyle.System;
            btnSalvar.Font = new Font("Broadway", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalvar.Location = new Point(268, 353);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(75, 41);
            btnSalvar.TabIndex = 5;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnFazerPedido
            // 
            btnFazerPedido.FlatStyle = FlatStyle.System;
            btnFazerPedido.Font = new Font("Broadway", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFazerPedido.Location = new Point(479, 353);
            btnFazerPedido.Name = "btnFazerPedido";
            btnFazerPedido.Size = new Size(82, 41);
            btnFazerPedido.TabIndex = 6;
            btnFazerPedido.Text = "Fazer Pedido";
            btnFazerPedido.UseVisualStyleBackColor = true;
            btnFazerPedido.Click += btnFazerPedido_Click;
            // 
            // btnCadastrarItens
            // 
            btnCadastrarItens.FlatStyle = FlatStyle.System;
            btnCadastrarItens.Font = new Font("Broadway", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCadastrarItens.Location = new Point(41, 344);
            btnCadastrarItens.Name = "btnCadastrarItens";
            btnCadastrarItens.Size = new Size(82, 41);
            btnCadastrarItens.TabIndex = 7;
            btnCadastrarItens.Text = "Cadastrar Itens";
            btnCadastrarItens.UseVisualStyleBackColor = true;
            btnCadastrarItens.Click += btnCadastrarItens_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(515, 41);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(655, 397);
            Controls.Add(label2);
            Controls.Add(btnCadastrarItens);
            Controls.Add(btnFazerPedido);
            Controls.Add(btnSalvar);
            Controls.Add(label1);
            Controls.Add(txtNome);
            Controls.Add(txtCPF);
            Controls.Add(dgvClientes);
            ForeColor = Color.FromArgb(255, 192, 192);
            Name = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvClientes;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtCPF;
        private TextBox txtNome;
        private Label label1;
        private Button btnSalvar;
        private Button btnFazerPedido;
        private Button btnCadastrarItens;
        private Label label2;
    }
}
