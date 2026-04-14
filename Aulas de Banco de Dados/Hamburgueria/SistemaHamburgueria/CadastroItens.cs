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
namespace SistemaHamburgueria
{
    public partial class CadastroItens : Form
    {
        public CadastroItens()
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
                string sqlinserir = " INSERT INTO itens (nome_produto,preco_unitario) values (@nome_produto,@preco_unitario)";
                MySqlCommand cmd = new MySqlCommand(sqlinserir, con);
                cmd.Parameters.AddWithValue("@nome_produto", txtNomeProduto.Text);
                cmd.Parameters.AddWithValue("@preco_unitario", Convert.ToInt32(TxtPreco.Text));


                cmd.ExecuteNonQuery();
                MessageBox.Show("Produto Cadastrado");
            }
            catch (Exception ex) { }
        }

      

        private void CadastroItens_Load(object sender, EventArgs e)
        {

        }

        private void btnfazerpedido_Click_1(object sender, EventArgs e)
        {
            FazerPedidos pedidos = new FazerPedidos();
            pedidos.Show();
            this.Hide();
            

        }
    }
}
