namespace RadioButton03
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
            rbMasculino = new RadioButton();
            rbFeminino = new RadioButton();
            lbAltura = new Label();
            groupBox1 = new GroupBox();
            txtAltura = new TextBox();
            lbIdeal = new Label();
            lbPeso = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // rbMasculino
            // 
            rbMasculino.AutoSize = true;
            rbMasculino.Location = new Point(6, 22);
            rbMasculino.Name = "rbMasculino";
            rbMasculino.Size = new Size(80, 19);
            rbMasculino.TabIndex = 0;
            rbMasculino.TabStop = true;
            rbMasculino.Text = "Masculino";
            rbMasculino.UseVisualStyleBackColor = true;
            rbMasculino.CheckedChanged += rbMasculino_CheckedChanged;
            // 
            // rbFeminino
            // 
            rbFeminino.AutoSize = true;
            rbFeminino.Location = new Point(161, 22);
            rbFeminino.Name = "rbFeminino";
            rbFeminino.Size = new Size(75, 19);
            rbFeminino.TabIndex = 1;
            rbFeminino.TabStop = true;
            rbFeminino.Text = "Feminino";
            rbFeminino.UseVisualStyleBackColor = true;
            rbFeminino.CheckedChanged += rbFeminino_CheckedChanged;
            // 
            // lbAltura
            // 
            lbAltura.AutoSize = true;
            lbAltura.Location = new Point(338, 39);
            lbAltura.Name = "lbAltura";
            lbAltura.Size = new Size(39, 15);
            lbAltura.TabIndex = 2;
            lbAltura.Text = "Altura";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbMasculino);
            groupBox1.Controls.Add(rbFeminino);
            groupBox1.Location = new Point(12, 30);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(279, 115);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Gênero";
            // 
            // txtAltura
            // 
            txtAltura.Location = new Point(338, 69);
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(100, 23);
            txtAltura.TabIndex = 4;
            // 
            // lbIdeal
            // 
            lbIdeal.AutoSize = true;
            lbIdeal.Location = new Point(110, 161);
            lbIdeal.Name = "lbIdeal";
            lbIdeal.Size = new Size(60, 15);
            lbIdeal.TabIndex = 5;
            lbIdeal.Text = "Peso Ideal";
            // 
            // lbPeso
            // 
            lbPeso.AutoSize = true;
            lbPeso.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbPeso.ForeColor = Color.Red;
            lbPeso.Location = new Point(101, 185);
            lbPeso.Name = "lbPeso";
            lbPeso.Size = new Size(79, 30);
            lbPeso.TabIndex = 6;
            lbPeso.Text = "000,00";
            lbPeso.Click += label3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(542, 233);
            Controls.Add(lbPeso);
            Controls.Add(lbIdeal);
            Controls.Add(txtAltura);
            Controls.Add(groupBox1);
            Controls.Add(lbAltura);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rbMasculino;
        private RadioButton rbFeminino;
        private Label lbAltura;
        private GroupBox groupBox1;
        private TextBox txtAltura;
        private Label lbIdeal;
        private Label lbPeso;
    }
}
