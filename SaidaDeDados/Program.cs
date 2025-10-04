Console.WriteLine("Saída de dados: Formatação");
Console.WriteLine();

int idade = 25;
string nome = "Maria";

// Escreve na mesma linha 'Maria tem 25 anos' - Concatenação ocm operador +

Console.WriteLine(nome + " tem " + idade + " anos");

// usar a interpolação de strings: $ -> para indicar a interpolação e {} -> para colocar as variáveis
Console.WriteLine($"{nome} tem {idade} anos");

// usar placeholders que usam {} com numeração com inicio em zero
Console.WriteLine("{0} tem {1} anos", nome, idade);

// ++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

Console.WriteLine("Saída de dados: Usando sequencia de escapes");

string local = "c:\\dados\\poesias.txt";

string frase = "Ele falou: \"Não fui eu\"";

Console.ReadLine();