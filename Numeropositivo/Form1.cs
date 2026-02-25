using System;

namespace Numeropositivo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num = int.Parse(textBox1.Text);
            for (int i = 1; i <= num; i++)
            {
                listBox1.Items.Add(i);

            }

               

        }
    }
}
