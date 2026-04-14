using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace conectandosql
{
    public partial class Form2 : Form
    {
        string conexao = "server=localhost;user=root;pwd=;database=lojainformatica";
        public Form2()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();


        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(conexao);
            try
            {


                con.Open();
                string sql = "INSERT INTO produtos (Nome,Categoria,Preco,Estoque) Values (@nome, @categoria, @preco, @estoque)";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nome", txtNome.Text);
                cmd.Parameters.AddWithValue("@categoria", txtCategoria.Text);
                cmd.Parameters.AddWithValue("@preco", txtPreco.Text);
                cmd.Parameters.AddWithValue("@estoque", txtEstoque.Text);


                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Cadastro concluido com Sucesso");
            }
            catch (Exception ex) 
                {
                    MessageBox.Show(ex.Message);
                }
            }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
