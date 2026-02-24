

/*
using Aula_02_programador;
temp x  =new temp();
Console.WriteLine("Qual a temperatura em Celsius:");

x.tempC = double.Parse(Console.ReadLine());

 x.tempF = (x.tempC * 9 / 5) + 32;

Console.WriteLine("A temperatura em Fahrenheit é: " + x.tempF);
*/





// Função para somar dois valores
/*
static void Soma(int a, int b)
{
    int soma = a + b;
    Console.WriteLine(soma);
}

Soma(5, 2);
Soma(5, 3);
Soma(5, 4); 
Soma(5, 5); 
*/

// Media de 3 notas, o úsuario colocara o seu nome e suas notas 
// e o programa mostrara o resultado

// Instanciamento 

using Aula_02_programador;

Media media = new Media();

media.Chamarnome();

media.Notamedia();

media.Resultado();