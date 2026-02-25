using System;

namespace Contagem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            for (int i = 0; i < 101; i++)
            {
               
                listBox1.Items.Add(i.ToString());

            }

                
        }
    }
}
