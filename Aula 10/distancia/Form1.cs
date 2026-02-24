namespace distancia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtkm_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double KM, PRECO;
            
            KM = Convert.ToDouble(txtkm.Text); 
            
            if (KM <= 200 )
            {
                PRECO = KM * 0.5;
                
            }
            else
            {
                PRECO = KM * 0.45;

                
            }
            txtpreco.Text = PRECO.ToString(); 
        }      
        
    }
}
