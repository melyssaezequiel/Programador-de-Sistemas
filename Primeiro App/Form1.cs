using System.Diagnostics.Eventing.Reader;

namespace Primeiro_App
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
             
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string nome = txtNome.Text; // pega o nome digitado no textbox
            if (nome == "SENAC") 
            {
                Mensagem.Text = "Aprovado";

            }
            else
            {
                Mensagem.Text = "Reprovado";

            }
        }
    }
}
