namespace Click
{
    partial class btn1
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
            button1 = new Button();
            btn2 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(62, 231);
            button1.Name = "button1";
            button1.Size = new Size(177, 68);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            button1.MouseDown += button1_MouseDown_1;
            // 
            // btn2
            // 
            btn2.Location = new Point(320, 231);
            btn2.Name = "btn2";
            btn2.Size = new Size(183, 60);
            btn2.TabIndex = 1;
            btn2.Text = "button2";
            btn2.UseVisualStyleBackColor = true;
            btn2.MouseEnter += btn2_MouseEnter;
            btn2.MouseLeave += btn2_MouseLeave;
            // 
            // btn1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn2);
            Controls.Add(button1);
            Name = "btn1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button btn2;
    }
}
