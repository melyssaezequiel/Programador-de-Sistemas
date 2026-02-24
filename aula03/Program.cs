/*static void imprimir(int a, int b)
{
    int soma = a + b;
    Console.WriteLine(soma);
}

imprimir(7, 4);



static int imprimir(int a, int b)
{
    return a + b;
}

Console.WriteLine(imprimir(7 , 4) + 3);

// Crie um metodo que peça mome e idade,
// e mostre na tela 

static void Dados ()
{
    string nome;
    int idade;

    Console.WriteLine(" escreva seu nome");
   nome = Console.ReadLine();
    Console.WriteLine(" escreva sua idade");
    idade = int.Parse(Console.ReadLine());
    Console.WriteLine($"seu nome é {nome} e sua idade é {idade}");
   
}
Dados();
*/
/*
// vamos criar um programa que nos diga se 
// o carro é novo ou velho, pelo ano de fabricacao
// se for acima de 2020 é novo senão é velho

int ano;

// entrada de dados 

Console.WriteLine(" escreva o ano do seu carro");
ano = int.Parse(Console.ReadLine());

// processo

if (ano > 2020)
{
    Console.WriteLine(" Carro novo");
}
else
{
    Console.WriteLine(" Carro antigo");
}*/

// crie um programa que peça dois numeros para o usuario
// depois de receber esses dois valores, o programa deve somar
// os dois, se essa soma for maior ou igual a 10, o programa deve tirar 7 do resultado.
// no final, o programa mostra esse movo valor na tela

using System.ComponentModel.Design;

int a, b, soma;

Console.WriteLine(" insira um numero");
a = int.Parse(Console.ReadLine());

Console.WriteLine(" insira outro numero");
b = int.Parse(Console.ReadLine());
soma = a + b;

if (soma >= 10 )
{
    int resultado;
    resultado = soma + 5;
    Console.WriteLine(resultado);
}

else
{
    int resultado;
    resultado = soma - 7;
    Console.WriteLine(resultado);

}
