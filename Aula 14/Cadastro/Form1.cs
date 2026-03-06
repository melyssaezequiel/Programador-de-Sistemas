namespace Cadastro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dataGridView1.ColumnCount = 3;
            dataGridView1.Columns[0].Name = "Nome";
            dataGridView1.Columns[1].Name = "Profissão";
            dataGridView1.Columns[2].Name = "CPF";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] cadastro = { textBox1.Text, textBox2.Text, textBox3.Text };
            dataGridView1.Rows.Add(cadastro);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string nomeProcurado = textBox4.Text.Trim();
            bool encontrado = false;
           
            for ( int i = 0; i < dataGridView1.Rows.Count; i++ )
            {   // 
                if (dataGridView1.Rows[i].Cells[0].Value.ToString() == nomeProcurado )
                {
                    dataGridView1.Rows[i].Selected = true;
                    dataGridView1.CurrentCell = dataGridView1.Rows[i].Cells[0];
                    encontrado = true;
                    break;

                }
            }
        }
    }



}
