double precodoproduto;
double contatotal = 0;
int codigocategoria;
int produtoatual;

Console.WriteLine("--- bem-Vindo a lanchonete escola Senai Barra funda---");
for (produtoatual = 1; produtoatual <=5; produtoatual++);
{
    Console.WriteLine("Passando o produto numero " + produtoatual);
    Console.WriteLine(" qual o preco deste produto? R$ ");
    precodoproduto = double.Parse(Console)







    codigocategoria = int.Parse(Console.ReadLine());
    switch(codigocategoria)
    {
        case 1:
        case 2:
        contatotal = contatotal + precodoproduto;
        Console.WriteLine("Produto comum somando ");
        break;
        case 3:
        contatotal = contatotal + precodoproduto *1.10;
        Console.WriteLine("Eletronicos somando com a taxa de 10% ");
        break;
        default:
        Console.WriteLine("Codigo Errado!!");
        break;
        }
    }
    Console.WriteLine("VALOR TOTAL A PAGAR: R$ " + contatotal);