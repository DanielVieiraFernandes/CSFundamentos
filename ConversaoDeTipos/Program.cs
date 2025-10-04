Console.WriteLine("## Conversão de Tipos ##\n");

int varInt = 100;

// Conversão implícita, pois eu consigo guardar 4 bytes em 8 bytes
double varDouble = varInt;

//byte -> 1 byte
//short -> 2 bytes
//int -> 4 bytes
//long -> 8 bytes

//float -> 4 bytes
//double -> 8 bytes
//decimal -> 16 bytes

Console.WriteLine(varDouble);

// Conversão implícita
// Isto é possível pois
// estou passando de um tipo que aloca uma quantidade menor de memória para quantidade maiores

int numeroInt = 2145678;
long numeroLong = numeroInt;
float numeroFloat = numeroInt;
double numeroDouble = numeroInt;
decimal numeroDecimal = numeroInt;

Console.WriteLine(numeroLong);
Console.WriteLine(numeroFloat);
Console.WriteLine(numeroDouble);
Console.WriteLine(numeroDecimal);

Console.WriteLine("\n\n ## Conversão Explícita \n");

// Como não posso alocar 8 bytes em 4 bytes, tenho que fazer uma conversão explícita
double varDouble1 = 12.456; // 8 bytes
int varInt1 = (int)varDouble1; // 4 bytes (perda de precisão)

int num1 = 10;
int num2 = 4;

// Mesmo assim, ele me exibe 2, pois como ele está dividindo números inteiros,
// ele considera o resultado no tipo de dados que foram definidas as variáveis
// Devemos fazer um cast explícito
float resultado = (float)num1 / num2; // 10/4 = 2.5

Console.ReadLine();

