
// Desenvolver um programa de computador que leia um valor numérico 
// inteiro entre os valores 1 e 12 e apresentar por extenso o nome do 
// / mês correspondente ao valor de entrada. Caso sejam fornecidos //
// valores menores que 1 e maior que 12, o programa deve apresentar a //
// mensagem de “valor inválido”.
/*
// VARIAVEIS
int mes;

// Entrada
mes = int.Parse(Console.ReadLine());

// Processo

switch ( mes)
{
    case 1:
        Console.WriteLine("Janeiro");
        break;
        case 2:
        Console.WriteLine("Fevereiro")
            ; break;
        case 3:
        Console.WriteLine("Março");
        break;
        case 4:
        Console.WriteLine("Abril");
        break;
        case 5:
        Console.WriteLine("Maio");
        break;
        case 6:
        Console.WriteLine("Junho");
        break;
        case 7:
        Console.WriteLine("Julho");
        break;
        case 8:
        Console.WriteLine("Agosto");
        break;
        case 9:
        Console.WriteLine("Setembro");
        break;
        case 10:
        Console.WriteLine("Outubro");
        break;
        case 11:
        Console.WriteLine("Novembro");
        break;
        case 12:
        Console.WriteLine("Dezembro");
        break;

        default:
        Console.WriteLine(" mes invalido");
        break;


}
*/

//Exercício 2: Operações matemáticas
//Enunciado
//Ler um caractere representando uma operação matemática:
//"1" para adição
//"2" para subtração
//"3" para multiplicação
//"4" para divisão
//Depois, ler dois números reais e aplicar a operação.
//Se o caractere for inválido, apresentar
//"Operação inválida".
int a, b;
int operacaçao;
Console.WriteLine(" digite 1 para adição, 2 para subtração,3 multiplicao,4 divisão");
operacaçao = int.Parse(Console.ReadLine());

Console.WriteLine(" Agora digite um numero");
a = int.Parse(Console.ReadLine());
Console.WriteLine(" Digite outro numero");
b = int.Parse(Console.ReadLine());

switch (operacaçao)
{
    case 1:
        Console.WriteLine(a+b);
        break;
        case 2: Console.WriteLine(b -a);
        break;
        case 3: Console.WriteLine( a *b);
        break;
        case 4 : Console.WriteLine(b/a);
        break;

        default:
        Console.WriteLine("0peração invalida");
        break;
}

