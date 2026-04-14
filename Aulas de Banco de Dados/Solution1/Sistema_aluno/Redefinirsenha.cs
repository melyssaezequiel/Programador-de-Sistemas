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
    public partial class Redefinirsenha : Form
    {
         string conexao = "server=localhost;user=root;database=sistema_aluno;";
        public Redefinirsenha()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           MySqlConnection con = new MySqlConnection(conexao);
            try
            {
               con.Open();
                string slq = "UPDATE usuario set senha = @senha where nome = @nome";
                MySqlCommand cmd = new MySqlCommand(slq, con);
                cmd.Parameters.AddWithValue("@nome",textBox1.Text);
                cmd.Parameters.AddWithValue("@senha", textBox2.Text);

                int linhas = cmd.ExecuteNonQuery();
                if (linhas > 0)
                {
                    MessageBox.Show("Senha Alterada");
                }
                else
                {
                    MessageBox.Show(" Usuario nao encontrado");
                }
                

                    
            }
            catch { }
            
        }
    }
}
