namespace TrocarValores
{
    partial class frmTrocaDeValores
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
            label2 = new Label();
            txtSegundoValor = new TextBox();
            txtPrimeiroValor = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 27);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 0;
            label1.Text = "Valor 1 :";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(131, 27);
            label2.Name = "label2";
            label2.Size = new Size(48, 15);
            label2.TabIndex = 1;
            label2.Text = "Valor 2 :";
            label2.Click += label2_Click;
            // 
            // txtSegundoValor
            // 
            txtSegundoValor.Location = new Point(172, 24);
            txtSegundoValor.Name = "txtSegundoValor";
            txtSegundoValor.Size = new Size(70, 23);
            txtSegundoValor.TabIndex = 2;
            // 
            // txtPrimeiroValor
            // 
            txtPrimeiroValor.Location = new Point(54, 24);
            txtPrimeiroValor.Name = "txtPrimeiroValor";
            txtPrimeiroValor.Size = new Size(70, 23);
            txtPrimeiroValor.TabIndex = 3;
            txtPrimeiroValor.TextChanged += txtPrimeiroValor_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.AppWorkspace;
            button1.Location = new Point(89, 50);
            button1.Name = "button1";
            button1.Size = new Size(90, 24);
            button1.TabIndex = 4;
            button1.Text = "Trocar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // frmTrocaDeValores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(249, 76);
            Controls.Add(button1);
            Controls.Add(txtPrimeiroValor);
            Controls.Add(txtSegundoValor);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "frmTrocaDeValores";
            Text = "Troca de Valores";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtSegundoValor;
        private TextBox txtPrimeiroValor;
        private Button button1;
    }
}
