using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace aula05
{
    internal class Cont

    {
        public int C, num;

        public void Numero()
        {
            while (C < 3)
            {
                Console.WriteLine("senac");
                C++;
            }
        }

        public void Numero2()
        {
            C = 50;

            while (C<= 100)
            {
                Console.WriteLine(C);
                C++;
            }

        }
        public void Numero3()
        {
            C = 10;

            while (C >=0)
            {
                Console.WriteLine(C);
                C--;

            }
            Console.WriteLine("FOGOS");
        }

        public void Numero4()
        {
             C = 1;

            Console.WriteLine(" insira um numero positivo");
            num = int.Parse(Console.ReadLine());

            while (num >= C)
            {
                Console.WriteLine(C);
                C++;
            }
        }
    }
      

}

              