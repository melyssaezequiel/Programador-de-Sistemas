using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aula_exercicios
{
    internal class Notas
    {
        int nota;
        public void Aluno()
        {
            Console.WriteLine(" Digite sua nota");
            nota = int.Parse(Console.ReadLine());

        }
        public void Avaliacao()
        {
            if(nota>=6)
            {
                Console.WriteLine(" aluno aprovado");

            }
            else
            {
                Console.WriteLine(" aluno reprovado");
            }
        }
    } 


          



    


    
}