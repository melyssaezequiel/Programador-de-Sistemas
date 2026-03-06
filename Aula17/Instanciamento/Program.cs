

// Elaborar um programa que efetue a leitura de dez nomes 
// de pessoas em uma Matriz " A " do tipo tipo e apresentalos 
//em seguida


using System;
using System.ComponentModel.Design;
using System.Runtime.ExceptionServices;
/*
string[] nomes = new string[10];

for (int i = 0; i < nomes.Length; i++)
{

    nomes[i] = Console.ReadLine();
    
}

for (int i = 0; i < nomes.Length; i++)
{
    Console.WriteLine(nomes[i] + " ");

}
*/

//Elabora um programa que leia oito elementos inteiros em

//uma matriz A do tipo vetor. Construir uma matriz B de mesma

//dimensão com os elementos da matriz A múltiplicados por 3.

//0 elemento B[1] deve ser igual a A[1]*3, o elemento B[2]

//deve ser igual a A[2]*3, ou seja B[i] = A[i]*3.

//A presentar a matriz B.
/*
int[] A =new int[8];
int [] B =new int[8];   
for (int i = 0; i <= A.Length; i++)
{

    A[i] = int.Parse ( Console.ReadLine () );
}

for ( int i = 0;i <= B .Length;i++)
{

    Console.WriteLine($" {A[i] } x 3 = {B[i] = A[i] * 3 }  "); 

}
*/

// Faca um programa que cadastre 5 nomes;
/*
string[] nomes = new string[5];

for (int i = 0; i < nomes.Length; i++)
{

    Console.WriteLine ($" cadastre o {i + 1} nomes" );
    nomes[i] = Console.ReadLine();

}

Console.WriteLine(" Escreva um nome e veja se esta no nosso cadastro");
string nomeProcurado = Console.ReadLine();


for (int i = 0; i < nomes.Length; i++)
{

    if (nomes[i] == nomeProcurado) 
    {
        Console.WriteLine(" Encontrado");
        break; // parar busca

    }

    else
    {
        Console.WriteLine(" Não foi Encontrado");
        break;
    }    

}
*/

// MATRIZES BIODIMENSIONAIS
/*
//Entrada
string[,] agenda = new string[3, 3];
int i;

Console.WriteLine(" === Cadastro de 3 pessoas");
// Processo
for (  i = 0; i < 3;  i++ )
{
    Console.WriteLine($"Pessoa {i + 1}: ");
    Console.WriteLine(" Nome : ");
    agenda[ i, 0] = Console.ReadLine();

    Console.WriteLine(" CPF : ");
    agenda[i, 1] = Console.ReadLine();

    Console.WriteLine(" Bairro : ");
    agenda[i, 2] = Console.ReadLine();
}

for (  i = 0;i < 3;i++ )
{
    Console.Write($" \n Pessoa { i + 1 }");
    Console.Write($" Nome : { agenda[i, 0]}");
    Console.Write($" CPF : { agenda[0, 1 ]}");
    Console.Write($" Bairro: { agenda[0,2]}");

}


Console.WriteLine(" \n ----------------\n");

// Sistema de pesquisa 

Console.WriteLine(" Pesquisa por CPF");
string ProcuraCPF;
ProcuraCPF = Console.ReadLine();

bool encontrado = false;

for (  i = 0; i <= 3;i++ )
{
   if ( agenda[i,1] == ProcuraCPF )
    {
        encontrado = true; 
        break;
    }
}

if ( encontrado == true )
{
    Console.Write($" Nome {agenda[i, 0]}");
    Console.Write ($" CPF { agenda[0,1] }");
    Console.Write($" Bairro {agenda[0, 2]}");
}
*/

//Exercício
//Desenvolver um programa em C# que simule o cadastro de
//3 veículos em uma locadora. Cada veículo deve ter:
//Placa, Modelo, Ano e Valor da diária
//Após o cadastro, o programa deve permitir consultar os veícul
//Faça o sistema de pesquisa sequencial pela placa do carro;
/*
string[,] localiza = new string[3,4];
int i;
Console.WriteLine(" === Cadastro de Veiculo");

Console.WriteLine("\n ---------------\n");

for ( i = 0; i < 3; i++)
{
  
        Console.WriteLine($"Veiculo {i + 1}: ");

        Console.WriteLine(" Placa : ");
        localiza[i, 0] = Console.ReadLine();

        Console.WriteLine(" Modelo : ");
        localiza[i, 1] = Console.ReadLine();

        
        Console.WriteLine(" Ano  : ");
        localiza[i, 2] = Console.ReadLine();

        Console.WriteLine(" Valor da Diaria: ");
        localiza[i, 3] = Console.ReadLine();



}

Console.WriteLine("\n ---------------\n");

Console.WriteLine(" Pesquisa por Placa");
Console.WriteLine("\n ---------------\n");
string Procuraplaca;
Procuraplaca = Console.ReadLine();
bool encontrada  = false;

Console.WriteLine("\n ---------------\n");
for  ( i = 0; i <=  3; i++)
{
    if (localiza[i,0] == Procuraplaca)

    {
        encontrada = true;
        break;
    }
    if (encontrada) break;
   
      
}
Console.WriteLine("\n ---------------\n");
if (encontrada = true)
{
    Console.WriteLine(" Veiculo encontrado");
    Console.Write($" Placa {localiza[i, 0]} ");
    Console.Write($" Modelo {localiza[i, 1]}");
    Console.Write($" Ano {localiza[i, 2]} ");
    Console.Write($" Valor da Diaria {localiza[i, 3]}");


}

else
{
    Console.WriteLine(" Veiculo nao encontrado");
}
*/

//Desenvolver um programa em C# que simule o cadastro de 3 produtos em um mercado. Cada produto deve ter:
//Nome, Código de barras, Preço e Quantidade em estoque Após o cadastro, o programa deve permitir consultar os produtos
//pelo código de barras e exibir todas as informações.
//Faça o sistema de pesquisa sequencial pelo código de barras; 
/*
string[,] cadastro = new string[3, 4];
int i;
Console.WriteLine(" Cadastro de produtos");

for ( i = 0; i < 3; i++)

{
    Console.WriteLine("\n ---------------\n");
    Console.WriteLine($"Produto{i + 1}: ");

    Console.WriteLine(" Nome : ");
    cadastro[i, 0] = Console.ReadLine();

    Console.WriteLine(" Codigo de barras : ");
    cadastro[ i, 1] = Console.ReadLine();

    Console.WriteLine(" Preço : ");
    cadastro[i, 2] = Console.ReadLine();


    Console.WriteLine(" Quantidade : ");
    cadastro[i, 3] = Console.ReadLine();

   
}
Console.WriteLine(" Pesquisa por codigo");
Console.WriteLine("\n ---------------\n");
string Procuracodigo;
Procuracodigo = Console.ReadLine();
bool encontrada = false;


Console.WriteLine("\n ---------------\n");
for (i = 0; i <= 3; i++)
{
    Console.WriteLine("\n ---------------\n");
    if (cadastro[i, 1] == Procuracodigo)

    {
        encontrada = true;
        break;
    }
    if (encontrada) break;


}
Console.WriteLine("\n ---------------\n");

if (encontrada = true)
{
    Console.WriteLine(" Produto encontrado ");
    Console.WriteLine($" Nome {cadastro[i, 0]} ");
    Console.WriteLine($"Codigo de barras  {cadastro[i, 1]}");
    Console.WriteLine($" Preço {cadastro[i, 2]} ");
    Console.WriteLine($" Quantidade {cadastro[i, 3]}");


}

else
{
    Console.WriteLine(" Produto não encontrado ");
}
*/

/// LISTA
/// 

List< string > nomes = new List< string >();
// nomes - nome da variavel
// new List <string>() - cria a lista

// adicionar informacoes 

nomes.Add(Console.ReadLine());
nomes.Add(Console.ReadLine());


// Mostrar dados 

Console.WriteLine(nomes[0]);
Console.WriteLine(nomes[1]);

Console.WriteLine("\n ---------------\n");

foreach (string s in nomes)
{
    Console.WriteLine(s);
}

// Removendo Itens

nomes.Remove(" SENAC");// remove pelo valor

nomes.RemoveAt(0); // remove pela posicão ou indice


// string - tipo de dado da list
// nomeVariavel - nome que da para cada item
// lista -  sua list, array, etc.


