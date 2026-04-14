namespace Sistema_aluno
{
    partial class login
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
            label3 = new Label();
            button1 = new Button();
            txtlogins = new TextBox();
            txtlogin = new TextBox();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(110, 76);
            label3.Name = "label3";
            label3.Size = new Size(99, 37);
            label3.TabIndex = 9;
            label3.Text = "LOGIN";
            // 
            // button1
            // 
            button1.Location = new Point(120, 217);
            button1.Name = "button1";
            button1.Size = new Size(75, 22);
            button1.TabIndex = 8;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtlogins
            // 
            txtlogins.Location = new Point(88, 174);
            txtlogins.Name = "txtlogins";
            txtlogins.PlaceholderText = "Senha";
            txtlogins.Size = new Size(142, 23);
            txtlogins.TabIndex = 7;
            // 
            // txtlogin
            // 
            txtlogin.Location = new Point(88, 131);
            txtlogin.Name = "txtlogin";
            txtlogin.PlaceholderText = "Usuario";
            txtlogin.Size = new Size(142, 23);
            txtlogin.TabIndex = 6;
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(304, 450);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(txtlogins);
            Controls.Add(txtlogin);
            Name = "login";
            Text = "login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Button button1;
        private TextBox txtlogins;
        private TextBox txtlogin;
    }
}