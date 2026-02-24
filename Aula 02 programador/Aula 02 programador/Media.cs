using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula_02_programador
{
    internal class Media
    {
        public double N1, N2, N3, Rmedia;
        public string Nome;

        public void Chamarnome()
        {
            Console.WriteLine(" Escreva seu nome ");
            Nome = Console.ReadLine();

        }
        public void Notamedia ()
        {
            Console.WriteLine(" Digite suas notas");
            N1 = double.Parse(Console.ReadLine());
            N2 = double.Parse(Console.ReadLine());  
            N3 = double.Parse(Console.ReadLine());
        }
        public void Resultado()
        {
            Rmedia =(N1 + N2 + N3)/3;
            Console.WriteLine(" sua media é:") Rmedia;

        }

    
    }
        
}
