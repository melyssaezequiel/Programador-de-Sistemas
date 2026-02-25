using System;

namespace Tabuada
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num = int.Parse(txtbox1.Text);


            for (int i = 1; i <= 10; i++)
            {
                int resultado = num * i;

                listBox1.Items.Add( num + " X " + i + " = " + resultado);
                txtbox1.Clear();
                txtbox1.Focus();

            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {  
            

        }
    }
}
