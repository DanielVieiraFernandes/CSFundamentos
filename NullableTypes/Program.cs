Console.WriteLine("## Nullable Types ##\n");

int valor = 100;
Console.WriteLine($"Valor: {valor}");

//Nullable<int> i = null;
//Nullable<double> d = null;
//Nullable<bool> b = null;

// para simplificar a declaração de tipos anuláveis utilizamos o ? após o tipo

int? i = null;
double? d = null;
bool? b = null;

Console.WriteLine(i);
Console.WriteLine(d);
Console.WriteLine(b);

int? a = 12;

int b1 = a ?? 0;

Console.WriteLine(b1);


// O compilador não permite operações entre tipos anuláveis e tipos não anuláveis

//int? x = 4;
//int y = 3;
//int z = x * y;

int? x = 4;
int? y = 3;
int? z = x * y;

int? nullableType = null;
Console.WriteLine(z);

if (nullableType.HasValue)
{
    Console.WriteLine($"Valor: {nullableType.Value}");
}
else
{
    Console.WriteLine("Valor nulo");
}


Console.ReadKey();