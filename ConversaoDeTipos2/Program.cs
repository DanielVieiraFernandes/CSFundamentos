Console.WriteLine("## Conversão de tipos 2 ## \n");

int valorInt = 1;
double valorDouble = 12.45;
decimal valorDecimal = 12.45678M;
bool valorBooleano = true;
string s1 = valorInt.ToString();
string s2 = valorDouble.ToString();
string s3 = valorDecimal.ToString();

Console.WriteLine(s1);
Console.WriteLine(s2);
Console.WriteLine(s3);

// Podemos obter sucesso ou uma **EXCEÇÃO**

Console.WriteLine(Convert.ToString(valorInt));
Console.WriteLine(Convert.ToDouble(valorInt));
Console.WriteLine(Convert.ToInt32(valorDouble));
Console.WriteLine(Convert.ToString(valorBooleano));

int varInt1 = 100000;

// Vai ocorrer uma exception pois, byte suporta de 0 a 255, logo por mais que a IDE não avise,
// ocorrerá uma exceção em tempo de execução
Console.WriteLine(Convert.ToByte(varInt1));

Console.ReadLine();

