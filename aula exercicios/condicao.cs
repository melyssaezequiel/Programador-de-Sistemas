using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula_exercicios
{
    internal class condicao

    {
        int a, b, soma;
        
        public void Chamarvalores()
        {
            Console.WriteLine(" 1 valor ");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("2 valor");
            b = int.Parse(Console.ReadLine());
        }

        public int Soma()
        {
            return a + b;
        }
    
    }  


}
 