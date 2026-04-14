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
    public partial class Relatorio : Form
    {
        public Relatorio()
        {
            InitializeComponent();
        }

        private void Relatorio_Load(object sender, EventArgs e)
        {
           Conexao conexao = new Conexao();
            MySqlConnection con = conexao.Conectar();

            string sql = "select " +
                "clientes.nome," +
                "clientes.cpf," +
                " itens.nome_produto" +
                "Compras.quantidade"+
                " from compras" +
                
                "INNER JOIN Clientes ON Compras.id_cliente = Clientes.id_clientes" +
           
                "INNER JOIN Itens ON Compras.id_item.id_item";

            MySqlDataAdapter da = new MySqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

        }


    }
}
