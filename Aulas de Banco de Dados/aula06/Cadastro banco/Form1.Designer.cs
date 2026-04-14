namespace Cadastro_banco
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
            txtIdade = new TextBox();
            txtNome = new TextBox();
            txtSalvar = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtIdade
            // 
            txtIdade.Location = new Point(316, 84);
            txtIdade.Name = "txtIdade";
            txtIdade.Size = new Size(90, 23);
            txtIdade.TabIndex = 0;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(68, 84);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(186, 23);
            txtNome.TabIndex = 1;
            txtNome.TextChanged += txtNome_TextChanged;
            // 
            // txtSalvar
            // 
            txtSalvar.Location = new Point(170, 147);
            txtSalvar.Name = "txtSalvar";
            txtSalvar.Size = new Size(140, 35);
            txtSalvar.TabIndex = 2;
            txtSalvar.Text = "Salvar";
            txtSalvar.UseVisualStyleBackColor = true;
            txtSalvar.Click += txtSalvar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(274, 87);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 3;
            label1.Text = "Idade";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 87);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 4;
            label2.Text = "Nome";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(446, 223);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtSalvar);
            Controls.Add(txtNome);
            Controls.Add(txtIdade);
            Name = "Form1";
            Text = "Cadastro";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtIdade;
        private TextBox txtNome;
        private Button txtSalvar;
        private Label label1;
        private Label label2;
    }
}
