namespace Sistema_aluno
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
            txtnome = new TextBox();
            txtsenha = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            lbesqueci = new Label();
            SuspendLayout();
            // 
            // txtnome
            // 
            txtnome.Location = new Point(110, 118);
            txtnome.Name = "txtnome";
            txtnome.Size = new Size(159, 23);
            txtnome.TabIndex = 0;
            txtnome.TextChanged += txtnome_TextChanged;
            // 
            // txtsenha
            // 
            txtsenha.Location = new Point(110, 160);
            txtsenha.Name = "txtsenha";
            txtsenha.PasswordChar = '*';
            txtsenha.Size = new Size(159, 23);
            txtsenha.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(63, 121);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 2;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(63, 163);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 3;
            label2.Text = "Senha";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(64, 65);
            label3.Name = "label3";
            label3.Size = new Size(224, 37);
            label3.TabIndex = 4;
            label3.Text = "Cadastrar Aluno";
            // 
            // button1
            // 
            button1.Location = new Point(141, 189);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 5;
            button1.Text = "Salvar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lbesqueci
            // 
            lbesqueci.AutoSize = true;
            lbesqueci.Location = new Point(141, 229);
            lbesqueci.Name = "lbesqueci";
            lbesqueci.Size = new Size(81, 15);
            lbesqueci.TabIndex = 6;
            lbesqueci.Text = "Esqueci senha";
            lbesqueci.Click += lbesqueci_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(344, 253);
            Controls.Add(lbesqueci);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtsenha);
            Controls.Add(txtnome);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtnome;
        private TextBox txtsenha;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button1;
        private Label lbesqueci;
    }
}
