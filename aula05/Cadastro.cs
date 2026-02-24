using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula05
{
    internal class Cadastro
    {

        public void Cadas()
        {
            while (true)
            {
                Console.WriteLine("== SISTEMA==");
                Console.WriteLine(" (1) CADASTRO ");
                Console.WriteLine(" (2) LOGIN ");
                Console.WriteLine(" (0) SAIR ");
                Console.WriteLine(" ESCOLHA ");
                int op = int.Parse(Console.ReadLine());
                

                switch(op)
                {
                    case 1:
                        Console.WriteLine(" FUNÇÂO CADASTRO");
                        break;
                        case 2:
                        Console.WriteLine(" FUNÇÂO LOGIN");
                        break;
                    case 0:
                        Console.WriteLine(" FUNÇÂO SAIR");
                        return;
                     default:
                        Console.WriteLine(" Opção invalida");
                        break;

                }
                Console.WriteLine(" Pressione ENTER para continuar");
                Console.ReadLine();

                Console.Clear();


            }
        }




    }
}
