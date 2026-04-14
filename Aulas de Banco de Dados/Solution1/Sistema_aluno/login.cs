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
namespace Sistema_aluno
{
    public partial class login : Form
    {
        string conexao = "server=localhost;user=root;database=sistema_aluno;";
        public login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection( conexao );
            try
            {
                con.Open();
                string sql = "SELECT COUNT(*) FROM usuarios where nome = @nome and senha =senha";
                MySqlCommand cmd = new MySqlCommand( sql, con );
                cmd.Parameters.AddWithValue("@nome",txtlogin.Text);
                cmd.Parameters.AddWithValue("@senha", txtlogins.Text);

                int resultado = Convert.ToInt32(cmd.ExecuteScalar());

                if (resultado > 0)
                {
                    MessageBox.Show(" Acesso Autorizado");
                }
                else
                {
                    MessageBox.Show("Usuario ou senha incorretos");
                }
            }
            catch { }
        }
    }
}
