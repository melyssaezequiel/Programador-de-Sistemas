using MySql.Data.MySqlClient;
namespace Sistema_aluno

{

    public partial class Form1 : Form
    {
        string conexao = "server=localhost;user=root;database=sistema_aluno;";
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(conexao);
            try
            {
                con.Open();
                string sql = "INSERT INTO usuario (nome,senha) Values (@nome,@senha)";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nome", txtnome.Text);
                cmd.Parameters.AddWithValue("@senha", txtsenha.Text);

                cmd.ExecuteNonQuery();
                con.Close();


                MessageBox.Show("CADASTRO CONCLUIDO COM SUCESSO");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }


        }

        private void txtnome_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbesqueci_Click(object sender, EventArgs e)
        {
            Redefinirsenha redefinirsenha = new Redefinirsenha();
            redefinirsenha.Show();
        }
    }
}
