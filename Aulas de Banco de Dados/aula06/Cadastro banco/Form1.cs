using MySql.Data.MySqlClient;
namespace Cadastro_banco

{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtSalvar_Click(object sender, EventArgs e)
        {

            string Conexao = " server =localhost;" + "user=root; passaword =; database = bd_escola";
            MySqlConnection con = new MySqlConnection(Conexao);
            string sql = "INSERT INTO tb_alunos (nomes,idade)" + "Values (@nome,@idade)";


            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@nome", txtNome.Text);
            cmd.Parameters.AddWithValue("@idade", txtIdade.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Cadastro concluido com Sucesso");
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
