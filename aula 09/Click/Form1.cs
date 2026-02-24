namespace Click
{
    public partial class btn1 : Form
    {
        public btn1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show(" ola mundo");
        }

        private void button1_MouseDown_1(object sender, MouseEventArgs e)
        {

        }

        private void btn2_MouseEnter(object sender, EventArgs e)
        {
            btn2.BackColor = Color.Orange;
        }

        private void btn2_MouseLeave(object sender, EventArgs e)
        {
            btn2.BackColor = SystemColors.Window;
        }
    }
}
