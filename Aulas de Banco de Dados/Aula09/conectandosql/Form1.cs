using MySql.Data.MySqlClient;
using System.Data;
namespace conectandosql
 
{
    public partial class Form1 : Form
    {
        string conexao = " server=localhost;user=root;pwd=;database=lojainformatica;"; // endereço 
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(conexao);
            try
            {

                con.Open();
                string sql = "SELECT * FROM Produtos;";
                MySqlDataAdapter cmd = new MySqlDataAdapter(sql, con); 
                // A tabela Virtual (DataTable)
                DataTable dt = new DataTable();

                cmd.Fill(dt);

                dgvProdutos.DataSource = dt;
            }
            catch { }


            

        }
    }
}
