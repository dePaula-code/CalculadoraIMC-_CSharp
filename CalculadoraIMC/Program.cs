// See https://aka.ms/new-console-template for more information
string resposta;

do
{
    Console.Clear();

string nome;
int idade;
double peso;
double altura;
double imc;
string classificacao;

Console.WriteLine("Para começar, me diga o seu nome? ");
nome = Console.ReadLine();

Console.WriteLine("Qual a sua idade, " + nome + "?");
idade = int.Parse(Console.ReadLine());

Console.WriteLine("Quanto você pesa?");
peso = double.Parse(Console.ReadLine());

Console.WriteLine("Qual a sua altura?");
altura = double.Parse(Console.ReadLine());

imc = peso / (altura * altura);
Console.WriteLine($"{nome}, seu IMC é: {imc:F2}");

classificacao = imc switch
{
    < 18.5 => "Abaixo do peso",
    < 24.9 => "Peso Normal",
    < 29.9 => "Sobrepeso",
    < 34.9 => "Obesidade Grau I",
    < 39.9 => "Obesidade Grau II",
    _ => "Obesidade Grau III"
};

Console.WriteLine($"Seu IMC é considerado: {classificacao}");

Console.WriteLine("\nDeseja calcular novamente? Digite Sim para reiniciar ou Não para fechar:");
resposta = Console.ReadLine().Trim().ToLower();
} while (resposta == "sim");


