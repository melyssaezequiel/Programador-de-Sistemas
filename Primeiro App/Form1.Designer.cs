namespace Primeiro_App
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
            btnVerificar = new Button();
            txtNome = new TextBox();
            Mensagem = new Label();
            SuspendLayout();
            // 
            // btnVerificar
            // 
            btnVerificar.Location = new Point(264, 177);
            btnVerificar.Name = "btnVerificar";
            btnVerificar.Size = new Size(123, 33);
            btnVerificar.TabIndex = 0;
            btnVerificar.Text = "Verificar";
            btnVerificar.UseVisualStyleBackColor = true;
            btnVerificar.Click += button1_Click;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(153, 148);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(370, 23);
            txtNome.TabIndex = 1;
            txtNome.TextChanged += textBox1_TextChanged;
            // 
            // Mensagem
            // 
            Mensagem.AutoSize = true;
            Mensagem.Location = new Point(307, 239);
            Mensagem.Name = "Mensagem";
            Mensagem.Size = new Size(38, 15);
            Mensagem.TabIndex = 2;
            Mensagem.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Mensagem);
            Controls.Add(txtNome);
            Controls.Add(btnVerificar);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVerificar;
        private TextBox txtNome;
        private Label Mensagem;
    }
}
