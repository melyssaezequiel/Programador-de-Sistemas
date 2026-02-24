namespace RadioButton03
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


        private void rbMasculino_CheckedChanged(object sender, EventArgs e)
        {

            Pesoideal();


        }

        private void rbFeminino_CheckedChanged(object sender, EventArgs e)
        {
            Pesoideal();
        }
        double altura, peso;
        public void Pesoideal()
        {
           if ( string.IsNullOrEmpty(txtAltura.Text ) )
            {
                lbPeso.Text = "";
                return;
            }
            
             // entrada
            altura = Convert.ToDouble(txtAltura.Text); 
            // Processo
            if ( rbMasculino.Checked == false )
            {
                peso = (62.1 * altura) - 44.7;
            }
            else if (rbFeminino.Checked == false )

            {
                peso = (72.7 * altura) - 58;
            }

            lbPeso.Text = peso.ToString();

        }

    }
}