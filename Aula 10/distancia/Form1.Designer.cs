namespace distancia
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
            txtkm = new TextBox();
            txtpreco = new TextBox();
            label2 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 88);
            label1.Name = "label1";
            label1.Size = new Size(100, 15);
            label1.TabIndex = 0;
            label1.Text = "Distancia em kms";
            // 
            // txtkm
            // 
            txtkm.Location = new Point(186, 85);
            txtkm.Name = "txtkm";
            txtkm.Size = new Size(100, 23);
            txtkm.TabIndex = 1;
            txtkm.TextChanged += txtkm_TextChanged;
            // 
            // txtpreco
            // 
            txtpreco.Location = new Point(440, 85);
            txtpreco.Name = "txtpreco";
            txtpreco.Size = new Size(122, 23);
            txtpreco.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(316, 88);
            label2.Name = "label2";
            label2.Size = new Size(109, 15);
            label2.TabIndex = 3;
            label2.Text = "Preço da Passagem";
            // 
            // button1
            // 
            button1.Location = new Point(251, 132);
            button1.Name = "button1";
            button1.Size = new Size(108, 25);
            button1.TabIndex = 4;
            button1.Text = "Calcular";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(589, 185);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(txtpreco);
            Controls.Add(txtkm);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtkm;
        private TextBox txtpreco;
        private Label label2;
        private Button button1;
    }
}
