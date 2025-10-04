Console.WriteLine("Definindo variáveis do tipo string, object e dynamic");
Console.WriteLine();

string nome = "Curso C#";
String titulo = "Curso de C# Essencial";

Console.WriteLine(nome);
Console.WriteLine(titulo);

// VALORES STRING SÃO IMUTÁVEIS
// AQUI É ALOCADO UM ESPAÇO NA MEMÓRIA
string valor = "Isto é uma string";

// AGORA, UM NOVO ESPAÇO É ALOCADO
valor = "Agora isto é outro valor";

//StringBuilder
// Com ele, você pode modificar o conteúdo sem alocar um novo espaço na memória

object nota = 10;
object valor1 = 8.55m;
object nome1 = "Curso C# Essencial";
object ativa = true;
object letra = 'A';

dynamic nota1 = 10;
dynamic valor2 = 8.55m;
dynamic nome2 = "Curso C# Essencial";
dynamic ativa1 = true;
dynamic letra1 = 'A';

Console.ReadLine();