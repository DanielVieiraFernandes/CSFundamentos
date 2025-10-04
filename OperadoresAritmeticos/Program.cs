Console.WriteLine("## Operadores Aritméticos ##\n");

Console.WriteLine("Informe o valor de X: ");
int x = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Informe o valor de Y: ");
int y = Convert.ToInt32(Console.ReadLine());


Console.WriteLine($"\nRaiz quadrada de x = {Math.Sqrt(x)}");
Console.WriteLine($"Potência de x elevado a y = {Math.Pow(x, y)}");
Console.WriteLine($"Menor valor entre x e y = {Math.Min(x, y)}");
Console.WriteLine($"Maior valor entre x e y = {Math.Max(x, y)}");
Console.WriteLine($"Cosseno de x = {Math.Cos(x)}");
Console.WriteLine($"Seno de x = {Math.Sin(x)}");
Console.WriteLine($"Exponencial de x = {Math.Exp(x)}");


//Console.WriteLine($"soma de x+y = {x + y}");
//Console.WriteLine($"subtração de x-y = {x - y}");
//Console.WriteLine($"multiplicação de x*y = {x * y}");
//Console.WriteLine($"divisão de x/y = {(double)x / y}");
//Console.WriteLine($"módulo de x%y = {x % y}");


Console.ReadKey();
