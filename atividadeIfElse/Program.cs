int idade;
Console.WriteLine("Digite sua idade: ");
int.TryParse(Console.ReadLine(), out idade);


char sexo;
Console.WriteLine("Digite seu sexo (M/F): ");
char.TryParse(Console.ReadLine().ToUpper(), out sexo);


bool possuiIngresso;
Console.WriteLine("Você possui ingresso? (true/false): ");
bool.TryParse(Console.ReadLine(), out possuiIngresso);


Console.WriteLine("\n Verificação com if-else:");


if ((possuiIngresso && idade >= 18) || (sexo == 'F' && idade >= 18))
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Olá, você pode entrar na festa!");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Desculpe, você não pode entrar na festa.");
}
Console.ResetColor();






int i;
Console.WriteLine("Digite sua idade: ");
int.TryParse(Console.ReadLine(), out i);


bool estudante;
Console.WriteLine("Tu é estudante? (true/false): ");
bool.TryParse(Console.ReadLine().ToUpper(), out estudante);


Console.WriteLine("\n Verificação com if-else:");


if ((estudante || i <= 60) || (i >= 12))
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Você vai receber desconto");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("não vai receber desconto");
}
Console.ResetColor();






int id;
Console.WriteLine("Digite sua idade: ");
int.TryParse(Console.ReadLine(), out id);

bool Assinatura;
Console.WriteLine("Você possui Assinatura? (true/false): ");
bool.TryParse(Console.ReadLine(), out Assinatura);


Console.WriteLine("\n Verificação com if-else:");


if ((Assinatura && id <= 16) || ( id <= 18))
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Pode jogar");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("ta podendo jogar n fi");
}
Console.ResetColor();








Console.WriteLine("Digite a primeira nota: ");
float nota1;
float.TryParse(Console.ReadLine(), out nota1);

Console.WriteLine("Digite a segunda nota: ");
float nota2;
float.TryParse(Console.ReadLine(), out nota2);

Console.WriteLine("Digite a terceira nota: ");
float nota3;
float.TryParse(Console.ReadLine(), out nota3);

float media = (nota1 + nota2 + nota3) / 3;
Console.WriteLine($"Média final: {media:F2}");

if (media >= 7)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Aluno aprovado.");
}
else if (media >= 5 && media < 7)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Aluno em recuperação.");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Aluno reprovado.");
}