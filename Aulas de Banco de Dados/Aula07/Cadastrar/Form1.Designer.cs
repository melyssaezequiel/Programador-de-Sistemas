namespace Cadastrar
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
            Cadastro = new GroupBox();
            lbemail = new Label();
            lbnome = new Label();
            txtEmailaluno = new TextBox();
            txtNomeAluno = new TextBox();
            btnSalvaraluno = new Button();
            groupBox2 = new GroupBox();
            txtObs = new RichTextBox();
            label7 = new Label();
            label5 = new Label();
            txtrenda = new TextBox();
            btnnome = new Label();
            label3 = new Label();
            txtnomefinanceiro = new TextBox();
            txtIDalunofinanceiro = new TextBox();
            btnsalvarfinanceiro = new Button();
            Cadastro.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // Cadastro
            // 
            Cadastro.BackColor = Color.WhiteSmoke;
            Cadastro.Controls.Add(lbemail);
            Cadastro.Controls.Add(lbnome);
            Cadastro.Controls.Add(txtEmailaluno);
            Cadastro.Controls.Add(txtNomeAluno);
            Cadastro.Controls.Add(btnSalvaraluno);
            Cadastro.ForeColor = SystemColors.ActiveCaptionText;
            Cadastro.Location = new Point(10, 12);
            Cadastro.Name = "Cadastro";
            Cadastro.Size = new Size(355, 98);
            Cadastro.TabIndex = 0;
            Cadastro.TabStop = false;
            Cadastro.Text = "Cadastro";
            // 
            // lbemail
            // 
            lbemail.AutoSize = true;
            lbemail.Location = new Point(18, 61);
            lbemail.Name = "lbemail";
            lbemail.Size = new Size(36, 15);
            lbemail.TabIndex = 4;
            lbemail.Text = "Email";
            // 
            // lbnome
            // 
            lbnome.AutoSize = true;
            lbnome.Location = new Point(14, 19);
            lbnome.Name = "lbnome";
            lbnome.Size = new Size(40, 15);
            lbnome.TabIndex = 3;
            lbnome.Text = "Nome";
            // 
            // txtEmailaluno
            // 
            txtEmailaluno.Location = new Point(93, 58);
            txtEmailaluno.Name = "txtEmailaluno";
            txtEmailaluno.Size = new Size(142, 23);
            txtEmailaluno.TabIndex = 2;
            // 
            // txtNomeAluno
            // 
            txtNomeAluno.Location = new Point(93, 11);
            txtNomeAluno.Name = "txtNomeAluno";
            txtNomeAluno.Size = new Size(142, 23);
            txtNomeAluno.TabIndex = 1;
            // 
            // btnSalvaraluno
            // 
            btnSalvaraluno.Location = new Point(273, 69);
            btnSalvaraluno.Name = "btnSalvaraluno";
            btnSalvaraluno.Size = new Size(75, 23);
            btnSalvaraluno.TabIndex = 0;
            btnSalvaraluno.Text = "Salvar";
            btnSalvaraluno.UseVisualStyleBackColor = true;
            btnSalvaraluno.Click += btnSalvaraluno_Click;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.WhiteSmoke;
            groupBox2.Controls.Add(txtObs);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(txtrenda);
            groupBox2.Controls.Add(btnnome);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(txtnomefinanceiro);
            groupBox2.Controls.Add(txtIDalunofinanceiro);
            groupBox2.Controls.Add(btnsalvarfinanceiro);
            groupBox2.Location = new Point(10, 146);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(355, 246);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Financeiro";
            // 
            // txtObs
            // 
            txtObs.Location = new Point(96, 150);
            txtObs.Name = "txtObs";
            txtObs.Size = new Size(138, 87);
            txtObs.TabIndex = 13;
            txtObs.Text = "";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(16, 153);
            label7.Name = "label7";
            label7.Size = new Size(74, 15);
            label7.TabIndex = 12;
            label7.Text = "Observaçoes";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(32, 115);
            label5.Name = "label5";
            label5.Size = new Size(40, 15);
            label5.TabIndex = 10;
            label5.Text = "Renda";
            // 
            // txtrenda
            // 
            txtrenda.Location = new Point(96, 112);
            txtrenda.Name = "txtrenda";
            txtrenda.Size = new Size(138, 23);
            txtrenda.TabIndex = 8;
            // 
            // btnnome
            // 
            btnnome.AutoSize = true;
            btnnome.Location = new Point(164, 37);
            btnnome.Name = "btnnome";
            btnnome.Size = new Size(40, 15);
            btnnome.TabIndex = 6;
            btnnome.Text = "Nome";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(54, 37);
            label3.Name = "label3";
            label3.Size = new Size(18, 15);
            label3.TabIndex = 5;
            label3.Text = "ID";
            // 
            // txtnomefinanceiro
            // 
            txtnomefinanceiro.Location = new Point(145, 55);
            txtnomefinanceiro.Name = "txtnomefinanceiro";
            txtnomefinanceiro.Size = new Size(89, 23);
            txtnomefinanceiro.TabIndex = 4;
            // 
            // txtIDalunofinanceiro
            // 
            txtIDalunofinanceiro.Location = new Point(32, 55);
            txtIDalunofinanceiro.Name = "txtIDalunofinanceiro";
            txtIDalunofinanceiro.Size = new Size(87, 23);
            txtIDalunofinanceiro.TabIndex = 3;
            // 
            // btnsalvarfinanceiro
            // 
            btnsalvarfinanceiro.Location = new Point(273, 213);
            btnsalvarfinanceiro.Name = "btnsalvarfinanceiro";
            btnsalvarfinanceiro.Size = new Size(75, 27);
            btnsalvarfinanceiro.TabIndex = 1;
            btnsalvarfinanceiro.Text = "Salvar";
            btnsalvarfinanceiro.UseVisualStyleBackColor = true;
            btnsalvarfinanceiro.Click += btnsalvarfinanceiro_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(377, 404);
            Controls.Add(groupBox2);
            Controls.Add(Cadastro);
            Name = "Form1";
            Text = "Cadastro";
            Cadastro.ResumeLayout(false);
            Cadastro.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox Cadastro;
        private TextBox txtNomeAluno;
        private Button btnSalvaraluno;
        private GroupBox groupBox2;
        private Button btnsalvarfinanceiro;
        private Label lbemail;
        private Label lbnome;
        private TextBox txtEmailaluno;
        private RichTextBox txtObs;
        private Label label7;
        private Label label5;
        private TextBox txtrenda;
        private Label btnnome;
        private Label label3;
        private TextBox txtnomefinanceiro;
        private TextBox txtIDalunofinanceiro;
    }
}
