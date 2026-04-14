using MySql.Data.MySqlClient;
using System.Data;
namespace SistemaHamburgueria
    
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Conexao conexao = new Conexao();
            MySqlConnection con = conexao.Conectar();

            try
            {
                con.Open();
                string sqlIserir = " Insert into Clientes (nome,cpf) Values (@nome, @cpf)";
                MySqlCommand cmd = new MySqlCommand(sqlIserir, con);
                cmd.Parameters.AddWithValue("@nome", txtNome.Text);
                cmd.Parameters.AddWithValue("@cpf", txtCPF.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Cliente Cadastrado com Sucesso");

                string sqlMostar = "SELECT * FROM Clientes";
                MySqlDataAdapter adp = new MySqlDataAdapter(sqlMostar, con);

                DataTable dt = new DataTable(); // Tabela Virtual

                adp.Fill(dt);

                dgvClientes.DataSource = dt;
            }

            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }



        private void btnFazerPedido_Click(object sender, EventArgs e)
        {
         

        }


        private void btnCadastrarItens_Click_1(object sender, EventArgs e)
        {
            CadastroItens itens = new CadastroItens();
            itens.Show();
            this.Hide();
        }
    }
}
