namespace Edson_InicioCSharp;

class Program
{
    static void Main(string[] args)
    {
        // Console.WriteLine("Hello, World!");

        // int idade = 25;
        // double altura = 1.75;
        // string nome = "João";
        // bool ativo = true;

        // Console.WriteLine(idade);
        // Console.WriteLine(altura);
        // Console.Write(nome);
        // Console.Write(ativo);

        // //Entrada de dados
        // Console.WriteLine("Digite seu nome:");
        // //nome recebe o que foi digitado e armazena
        // string nome = Console.ReadLine();

        // Console.WriteLine("Digite sua idade:");
        // //Pega o resultado digitado, que é uma string, e converte para int
        // int idade = int.Parse(Console.ReadLine());

        // //Concatenação dos dados:
        // Console.WriteLine("Nome: " + nome);
        // Console.WriteLine("Idade: " + idade);

        // //Interpolação de dados:
        // Console.WriteLine($"Olá, eu sou ${nome}, tenho ${idade} anos.");

        //Adição
        int n1 = 10;
        int n2 = 5;
        int soma = n1+n2;

        Console.WriteLine("Soma:" + soma);

        //Operadores Matemáticos
        //Soma ->       int soma = a + b
        //subtração ->  int sub = a - b
        //multiplicação ->  int mult = a * b
        //divisão ->    int div = a / b
        //resto da divisão ->   int resto = a % b

        // Operadores Racionais
        // Retorna sempre um booleano (verdadeiro/falso)
        // Igual ->     num 1 == num 2
        // Diferente -> num 1 != num 2
        // Maior ->     num 1 > num 2
        // Menor ->     num 1 < num 2
        // MenorOuIgual ->      num 1 <= num 2

        int idade =18;

        bool maiorDeIdade = idade >=18; // true/false
        bool maiorDeIdade = idade < 18;

        Console.WriteLine("Maior de Idade");
        Console.WriteLine("Menor de idade");

        // Operadores Lógicos
        /*
            Operador And (E) -> &&
                -> valida se todas as condições forem verdadeiras, retorna true - caso contrario, retorna false.
                -> amarelo && branco -> false
                -> branco && branco -> true

                Operador OR(OU) -> ||
                -> valida se pelo menos uma condição é verdadeira, se as duas forem falsas, retorna falso.
                -> hoje == "Sexta" || hoje == "Sábado" -> true
                -> hoje == "Segunda" || hoje ==" Sábado" -> false

                Operador NOT (NÃO) -> |
                -> inverte a condição, se for true vira false e se for false vira true
                -> |true -> false
                -> | false -> true
                */

                // bool condicao 1 = true;
                // bool condicao 2 = false;

                // Console.WriteLine(condicao 1 && condicao 2 ); // false
                // Console.WriteLine(condicao 1 || condicao 2 ); // true
                // Console.WriteLine(!condicao 1) // false

                // int idade = 20;
                // bool possuiCarteira = false;

                // bool podeDirigir = idade >= 18 && possuiCarteira;
                // Console.WriteLine("Pode dirigir:" + podeDirigir ); // false

                // int numero = 5;

                // bool resultado = numero < 0 || numero > 10;
                
                // Console.WriteLine("Fora do intervalo 0 a 10:" + resultado); // false

                // bool estaChovendo = false;

                // Console.WriteLine(!estaChovendo); // verdadeiro

                Console.WriteLine("Digite um número:");
                int numero = int.Parse(Console.ReadLine());

                Console.WriteLine("Dobro:" + (numero * 2));

                //int dobro = numero * 2;
                //Console.WriteLine("Dobro: " + dobro);

                Console.WriteLine("Digite o usuario")

                




            









    }
}
