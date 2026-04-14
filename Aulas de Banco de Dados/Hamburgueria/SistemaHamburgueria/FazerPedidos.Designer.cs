namespace SistemaHamburgueria
{
    partial class FazerPedidos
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
            label1 = new Label();
            numQuantidade = new NumericUpDown();
            btnRelatorio = new Button();
            btnSalvarP = new Button();
            cbItens = new ComboBox();
            cbClientes = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)numQuantidade).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Broadway", 26.25F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(305, 105);
            label1.Name = "label1";
            label1.Size = new Size(175, 40);
            label1.TabIndex = 11;
            label1.Text = "Pedidos";
            // 
            // numQuantidade
            // 
            numQuantidade.Location = new Point(512, 243);
            numQuantidade.Name = "numQuantidade";
            numQuantidade.Size = new Size(144, 23);
            numQuantidade.TabIndex = 10;
            // 
            // btnRelatorio
            // 
            btnRelatorio.ForeColor = SystemColors.ActiveCaptionText;
            btnRelatorio.Location = new Point(502, 323);
            btnRelatorio.Name = "btnRelatorio";
            btnRelatorio.Size = new Size(75, 23);
            btnRelatorio.TabIndex = 9;
            btnRelatorio.Text = "Relatorio";
            btnRelatorio.UseVisualStyleBackColor = true;
            btnRelatorio.Click += btnRelatorio_Click;
            // 
            // btnSalvarP
            // 
            btnSalvarP.ForeColor = SystemColors.ActiveCaptionText;
            btnSalvarP.Location = new Point(210, 323);
            btnSalvarP.Name = "btnSalvarP";
            btnSalvarP.Size = new Size(75, 23);
            btnSalvarP.TabIndex = 8;
            btnSalvarP.Text = "Salvar";
            btnSalvarP.UseVisualStyleBackColor = true;
            btnSalvarP.Click += btnSalvarP_Click;
            // 
            // cbItens
            // 
            cbItens.FormattingEnabled = true;
            cbItens.Location = new Point(144, 261);
            cbItens.Name = "cbItens";
            cbItens.Size = new Size(234, 23);
            cbItens.TabIndex = 7;
            // 
            // cbClientes
            // 
            cbClientes.FormattingEnabled = true;
            cbClientes.Location = new Point(144, 202);
            cbClientes.Name = "cbClientes";
            cbClientes.Size = new Size(234, 23);
            cbClientes.TabIndex = 6;
            // 
            // FazerPedidos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(numQuantidade);
            Controls.Add(btnRelatorio);
            Controls.Add(btnSalvarP);
            Controls.Add(cbItens);
            Controls.Add(cbClientes);
            ForeColor = SystemColors.ButtonHighlight;
            Name = "FazerPedidos";
            Text = "FazerPedidos";
            Load += FazerPedidos_Load;
            ((System.ComponentModel.ISupportInitialize)numQuantidade).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private NumericUpDown numQuantidade;
        private Button btnRelatorio;
        private Button btnSalvarP;
        private ComboBox cbItens;
        private ComboBox cbClientes;
    }
}