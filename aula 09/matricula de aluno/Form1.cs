using System.Windows.Forms;

namespace matricula_de_aluno
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtAniversario_Enter(object sender, EventArgs e)
        {
            if (txtNascimento.Text.Trim().Length < 4)
            {
                MessageBox.Show(" É preciso informar o ano ");
                txtNascimento.Focus();
            }


        }

        private void txtAniversario_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (Convert.ToInt32(txtAniversario.Text) <=
                Convert.ToInt32(txtNascimento.Text))
            {
                MessageBox.Show(" O ano do anoversario deve ser superior");

            }


        }

        private void btnIdentificarCategorias_Click(object sender, EventArgs e)
        {
            if (txtnome.Text == String.Empty || txtNascimento.Text == String.Empty || txtAniversario.Text == String.Empty)
            {
                MessageBox.Show(" Todos os dados devem ser informados");
            }
            else 
            {
                int idade = Convert.ToInt32(txtAniversario.Text) - Convert.ToInt32(txtNascimento.Text);
                if (idade > 17)
                {
                    txtcategoria.Text = " Adulto";
                }
                else if (idade > 13)
                {
                    txtcategoria.Text = " juvenil";

                }
                else if (idade > 10)
                {
                    txtcategoria.Text = " Juvenil A ";

                }
                else if (idade > 7)
                {
                    txtcategoria.Text = " Infantil B";
                }
                else if (idade >= 5)
                {
                    txtcategoria.Text = " Infantil A ";

                }
                else
                {
                    txtcategoria.Text = " Não existe Categoria";
                }

            }
        }
    }
}