namespace conectandosql
{
    partial class Form2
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
            txtNome = new TextBox();
            txtCategoria = new TextBox();
            txtPreco = new TextBox();
            txtEstoque = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnAtualizar = new Button();
            btntabela = new Button();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.Location = new Point(164, 94);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(158, 23);
            txtNome.TabIndex = 0;
            // 
            // txtCategoria
            // 
            txtCategoria.Location = new Point(164, 130);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(158, 23);
            txtCategoria.TabIndex = 1;
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(164, 169);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(158, 23);
            txtPreco.TabIndex = 2;
            // 
            // txtEstoque
            // 
            txtEstoque.Location = new Point(164, 212);
            txtEstoque.Name = "txtEstoque";
            txtEstoque.Size = new Size(158, 23);
            txtEstoque.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(88, 94);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 4;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(88, 138);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 5;
            label2.Text = "Categoria";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(91, 177);
            label3.Name = "label3";
            label3.Size = new Size(37, 15);
            label3.TabIndex = 6;
            label3.Text = "Preço";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(91, 220);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 7;
            label4.Text = "Estoque";
            // 
            // btnAtualizar
            // 
            btnAtualizar.Location = new Point(212, 270);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(75, 23);
            btnAtualizar.TabIndex = 8;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = true;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // btntabela
            // 
            btntabela.Location = new Point(212, 299);
            btntabela.Name = "btntabela";
            btntabela.Size = new Size(75, 23);
            btntabela.TabIndex = 9;
            btntabela.Text = "Ir Tabela";
            btntabela.UseVisualStyleBackColor = true;
            btntabela.Click += button2_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(379, 351);
            Controls.Add(btntabela);
            Controls.Add(btnAtualizar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtEstoque);
            Controls.Add(txtPreco);
            Controls.Add(txtCategoria);
            Controls.Add(txtNome);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNome;
        private TextBox txtCategoria;
        private TextBox txtPreco;
        private TextBox txtEstoque;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnAtualizar;
        private Button btntabela;
    }
}