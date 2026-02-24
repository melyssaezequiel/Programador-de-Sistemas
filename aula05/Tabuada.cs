using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula05
{
    internal class Tabuada
    {
        public int cont, numero, resultado;

        
       public void Calculo()
        {
            Console.WriteLine(" digite um numero inteiro");
            numero = int.Parse(Console.ReadLine());

            while (cont <= 10)
            {
               resultado = numero * cont;
               Console.WriteLine(numero + " x " + cont + " = " + resultado);
                cont++;
            }
        }




       


        
    }
}
