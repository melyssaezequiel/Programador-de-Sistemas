namespace matricula_de_aluno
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
            label1 = new Label();
            txtnome = new TextBox();
            txtNascimento = new TextBox();
            txtAniversario = new TextBox();
            txtcategoria = new TextBox();
            label2 = new Label();
            label3 = new Label();
            btnIdentificarCategorias = new Button();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(9, 17);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 0;
            label1.Text = "Nome :";
            // 
            // txtnome
            // 
            txtnome.Location = new Point(61, 12);
            txtnome.Name = "txtnome";
            txtnome.Size = new Size(414, 23);
            txtnome.TabIndex = 1;
            // 
            // txtNascimento
            // 
            txtNascimento.Location = new Point(114, 48);
            txtNascimento.Name = "txtNascimento";
            txtNascimento.Size = new Size(163, 23);
            txtNascimento.TabIndex = 2;
            // 
            // txtAniversario
            // 
            txtAniversario.Location = new Point(422, 48);
            txtAniversario.Name = "txtAniversario";
            txtAniversario.Size = new Size(156, 23);
            txtAniversario.TabIndex = 3;
            txtAniversario.Enter += txtAniversario_Enter;
            txtAniversario.Validating += txtAniversario_Validating;
            // 
            // txtcategoria
            // 
            txtcategoria.BackColor = Color.Beige;
            txtcategoria.ForeColor = SystemColors.Info;
            txtcategoria.Location = new Point(303, 96);
            txtcategoria.Name = "txtcategoria";
            txtcategoria.Size = new Size(198, 23);
            txtcategoria.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 51);
            label2.Name = "label2";
            label2.Size = new Size(99, 15);
            label2.TabIndex = 5;
            label2.Text = "Ano Nascimento:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(283, 51);
            label3.Name = "label3";
            label3.Size = new Size(133, 15);
            label3.TabIndex = 6;
            label3.Text = "Ano Ultimo Aniversario:";
            label3.Click += label3_Click;
            // 
            // btnIdentificarCategorias
            // 
            btnIdentificarCategorias.BackColor = SystemColors.ButtonHighlight;
            btnIdentificarCategorias.Location = new Point(14, 93);
            btnIdentificarCategorias.Name = "btnIdentificarCategorias";
            btnIdentificarCategorias.Size = new Size(185, 27);
            btnIdentificarCategorias.TabIndex = 7;
            btnIdentificarCategorias.Text = "Identicar Categorias";
            btnIdentificarCategorias.UseVisualStyleBackColor = false;
            btnIdentificarCategorias.Click += btnIdentificarCategorias_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(225, 99);
            label4.Name = "label4";
            label4.Size = new Size(64, 15);
            label4.TabIndex = 8;
            label4.Text = "Categoria :";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(593, 140);
            Controls.Add(label4);
            Controls.Add(btnIdentificarCategorias);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtcategoria);
            Controls.Add(txtAniversario);
            Controls.Add(txtNascimento);
            Controls.Add(txtnome);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Matricula de Aluno";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtnome;
        private TextBox txtNascimento;
        private TextBox txtAniversario;
        private TextBox txtcategoria;
        private Label label2;
        private Label label3;
        private Button btnIdentificarCategorias;
        private Label label4;
    }
}
