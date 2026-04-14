using MySql.Data.MySqlClient;

namespace Cadastrar
{ // Endereço conexão com SQL
    public partial class Form1 : Form
    {
        string conexao = "server=localhost;user=root;password=;database=escolaparticular";
        int IDgerado;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSalvaraluno_Click(object sender, EventArgs e)
        {
           
           

            // Conexão para se tornar real

            MySqlConnection con = new MySqlConnection(conexao);

            try
            {
                con.Open();
                string Sql = "INSERT INTO ALUNO(nome, email)" + "Values (@nome, @email); SELECT LAST_INSERT_ID()";
                MySqlCommand cmd = new MySqlCommand(Sql, con);
                cmd.Parameters.AddWithValue("@nome", txtNomeAluno.Text);
                cmd.Parameters.AddWithValue("@email", txtEmailaluno.Text);
                
                // 1 O banco devolve o ID
                IDgerado = Convert.ToInt32(cmd.ExecuteScalar());
                txtIDalunofinanceiro.Text = IDgerado.ToString();
                txtnomefinanceiro.Text = txtNomeAluno.Text;
                


                //é um método muito comum no C#
                // com ADO.NET, usado quando você quer executar comandos
                //  SQL que NÃO retornam resultados.
                // Quando usar? 

                //Use ExecuteNonQuery() quando o comando SQL for: 

                //UPDATE

                //DELETE

                //CREATE TABLE

                //ALTER TABLE

                //DROP TABLE
                con.Close();
                MessageBox.Show(" seu cadastro foi realizado com sucesso");

            }

            catch (Exception ex) 
            { MessageBox.Show(ex.Message); }

        }

        private void btnsalvarfinanceiro_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(conexao);
            try
            {
                con.Open();
                string sql = "INSERT INTO RENDA (renda_familiar,observacoes,fk_aluno)" + "VALUES (@renda_familiar,@observacoes,@id)";
                
              MySqlCommand cmd = new MySqlCommand(sql, con);
              cmd.Parameters.AddWithValue ("@renda_familiar",txtrenda.Text);
                cmd.Parameters.AddWithValue("@observacoes", txtObs.Text);
                cmd.Parameters.AddWithValue("@id", IDgerado);
                cmd.ExecuteNonQuery();
                MessageBox.Show(" Cadastro completo");
                con.Close();
            }
            catch ( Exception ex) { }
            
        } 
    }
}
