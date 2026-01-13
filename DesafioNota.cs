int notaMedia = 4;

if (notaMedia >= 5)
{
    Console.WriteLine("Nota suficiente para aprovação");
}
else
{
    Console.WriteLine("Nota não suficiente para aprovação");
}

List<string> linguagens = new List<string>()
{
    "Java", "Python", "C#", "JavaScript", "C++", "Lua"
};

Console.WriteLine(linguagens[2]);

Console.Write("Digite um número: ");
string numeroEscolhido = Console.ReadLine()!;
int numeroEscolhidoInt = int.Parse(numeroEscolhido);

switch (numeroEscolhidoInt)
{
    case 0: Console.WriteLine(linguagens[0]);
        break;
    case 1: Console.WriteLine(linguagens[1]);
        break;
    case 2: Console.WriteLine(linguagens[2]);
        break;
    case 3: Console.WriteLine(linguagens[3]);
        break;
    case 4: Console.WriteLine(linguagens[4]);
        break;
    case 5: Console.WriteLine(linguagens[5]);
        break;
    default: Console.WriteLine("Opção inválida");
        break;
}