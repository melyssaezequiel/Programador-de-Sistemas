using MySql.Data.MySqlClient;
using System.Data;
namespace Cadastroescolaq
{
    public partial class Form1 : Form
    {
        string conexao = " server=localhost;user=root;pwd=;database=db_escolaq;";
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

                string Sql = "INSERT INTO ALUNOS(nome, email) VAlUES (@nome,@email)";
                MySqlCommand cmd = new MySqlCommand(Sql, con);
                cmd.Parameters.AddWithValue("@nome", txtNome.Text);
                cmd.Parameters.AddWithValue("@email",txtEmail.Text);

                cmd.ExecuteNonQuery();

                string sqll = "SELECT * FROM Alunos;";
                MySqlDataAdapter cmdd = new MySqlDataAdapter(sqll, con);
                DataTable dt = new DataTable();
               cmdd .Fill(dt);  
             DgvAlunos.DataSource = dt;

            }
            catch (Exception ex) { }

        }
    }
}