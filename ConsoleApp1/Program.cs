namespace Application;

class Program
{
    static void Main(string[] args)
    {
        decimal num1;
        decimal num2;
        int opcao = 0;
        while (opcao != 5)
        {
            Console.WriteLine("\n==========CALCULADORA==========\n");
            Console.WriteLine("1) SOMAR");
            Console.WriteLine("2) SUBTRAIR");
            Console.WriteLine("3) MULTIPLICAR");
            Console.WriteLine("4) DIVIDIR");
            Console.WriteLine("5) SAIR");

            Console.WriteLine("\nEscolha uma opção: ");

            int.TryParse(Console.ReadLine(), out opcao);
            
            switch (opcao)
            {
                case 1:
                    num1 = LerNumero("Digite o primeiro numero: ");
                    num2 = LerNumero("Digite o segundo numero: ");

                    decimal soma = num1 + num2;
                    Console.WriteLine($"    {num1} + {num2} = {soma} ");
                    break;
                case 2:
                    num1 = LerNumero("Digite o primeiro numero: ");
                    num2 = LerNumero("Digite o segundo numero: ");

                    decimal sub = num1 - num2;
                    Console.WriteLine($"    {num1} - {num2} = {sub} ");
                    break;
                case 3:
                    num1 = LerNumero("Digite o primeiro numero: ");
                    num2 = LerNumero("Digite o segundo numero: ");

                    decimal mult = num1 * num2;
                    Console.WriteLine($"    {num1} * {num2} = {mult} ");
                    break;
                case 4:
                    num1 = LerNumero("Digite o primeiro numero: ");
                    num2 = LerNumero("Digite o segundo numero: ");

                    if (num2 != 0)
                    {
                        decimal div = num1 / num2;
                        Console.WriteLine($"    {num1} / {num2} = {div} ");
                    }
                    else
                    {
                        Console.WriteLine("\nDivisão por zero é invalida");
                    }
                    break;
                case 5:
                    return;
                default:
                    Console.WriteLine("\nOpção invalida");
                    break;
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
            Console.Clear();

        }

        static decimal LerNumero(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string? entrada = Console.ReadLine()?.Replace('.', ',');

                if (decimal.TryParse(entrada, out decimal numero))
                {
                    return numero;
                }

                Console.WriteLine("\nDigite apenas numeros\n");                             
            }
        }
    }
}





//1
/*
try
{
    opcao = int.Parse(Console.ReadLine());
}
catch 
{
    opcao = 0;
}
*/

//