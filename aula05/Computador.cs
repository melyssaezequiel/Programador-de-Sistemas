using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula05
{
    internal class Computador
    {
        public int N;

        public void Cont ()
        {
            N = 1;
            while (N <= 100)
            {
                Console.WriteLine(N);
                N++;
            }
        }

    }
}
