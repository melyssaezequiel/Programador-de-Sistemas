// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");



/*
for ( int i = 0; i < 3; i++ )
{
    Console.WriteLine(" oi ");

}
*/

// FAREMOS UM PROGRAMA QUE ESCREVA 0 A 100
/*
for ( int i = 0; i < 101; i++ )
{
    Console.WriteLine(i);
}

*/

// FAREMOS UM PROGRAMA QUE ESCREVA 50 A 100
/*
  
for (int i = 50; i < 100; i++)
{
    Console.WriteLine(i);
}

*/

// CONTAGEM REGRESSIVA
/*
for (int i = 10; i > 0; i--)
{
    Console.WriteLine(i);
    
}
Console.WriteLine(" fogos");
*/

// NUMERO POSITIVO
/*
Console.WriteLine(" Digite um numero");
int num = int.Parse(Console.ReadLine());

for ( int i = 1; i <= num; i++)
{
    Console.WriteLine(i);
}
*/

// TABUADA
Console.WriteLine(" digite um numero");
int num = int.Parse(Console.ReadLine());

for (int i = 1 ; i <= 10; i++)
{
    Console.WriteLine ( num + "x" + i + "=" + i*num ); 
}

