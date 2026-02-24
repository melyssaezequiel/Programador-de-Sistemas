namespace RadioButton02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void rbAmarelo_CheckedChanged(object sender, EventArgs e)
        {

            if (rbAzul.Checked == false)
            {
                MessageBox.Show(rbAmarelo.Text);
            }
        }

        private void rbAzul_CheckedChanged(object sender, EventArgs e)
        {
            if (rbAmarelo.Checked == false)
            {
                MessageBox.Show(rbAzul.Text);
            }
        }
    }
}
