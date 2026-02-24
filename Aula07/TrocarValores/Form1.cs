namespace TrocarValores
{
    public partial class frmTrocaDeValores : Form
    {
        public frmTrocaDeValores()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string troca = txtPrimeiroValor.Text;

            txtPrimeiroValor.Text = txtSegundoValor.Text;
            txtSegundoValor.Text = troca;    

            MessageBox.Show(" Troca de valores concluida",
                "informação", MessageBoxButtons.OK,
                MessageBoxIcon.Information);

        }

        private void txtPrimeiroValor_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
