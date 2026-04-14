using MySql.Data.MySqlClient;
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
    public partial class FazerPedidos : Form
    {
        public FazerPedidos()
        {
            InitializeComponent();
        }

        private void FazerPedidos_Load(object sender, EventArgs e)
        {
            Conexao conexao = new Conexao();
            MySqlConnection coon = conexao.Conectar();
            try
            {

                coon.Open();
                string sql = "SELECT * FROM CLIENTES";
                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, coon);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cbClientes.DataSource = dt;
                cbClientes.DisplayMember = "nome";
                cbClientes.ValueMember = "id_cliente";
                string itenssql = "SELECT * FROM ITENS";
                MySqlDataAdapter adp = new MySqlDataAdapter(itenssql, coon);

                DataTable dt2 = new DataTable();
                adp.Fill(dt2);

                cbItens.DataSource = dt2;
                cbItens.DisplayMember = "nome_produto";
                cbItens.DisplayMember = "id_item";


            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }

        }

        private void btnSalvarP_Click(object sender, EventArgs e)
        {
            int idCliente = Convert.ToInt32(cbClientes.SelectedValue);
            int iditem = Convert.ToInt32(cbItens.SelectedValue);
            int quantidade = Convert.ToInt32(numQuantidade.Value);

            Conexao conexao = new Conexao();
            MySqlConnection conn = conexao.Conectar();
            try
            {
                conn.Open();
                string sql = "insert into Compras(id_cliente, id_item,quantidade) values (@cliente,@item,@qtd)";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@cliente", idCliente);
                cmd.Parameters.AddWithValue("@item", iditem);
                cmd.Parameters.AddWithValue("@qtd", quantidade);

                MessageBox.Show("compra salva com sucesso");

                cmd.ExecuteNonQuery();
            }
            catch { }
        }

        private void btnRelatorio_Click(object sender, EventArgs e)
        {
            Relatorio relatorio = new Relatorio();
                relatorio.Show();
            this.Hide();
        }
    }
}
