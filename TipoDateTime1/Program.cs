Console.WriteLine("## Struct DateTime ##\n");

DateTime dataAtual = DateTime.Now;
Console.WriteLine($"hoje: {dataAtual}");

// extrair informações da data atual

Console.WriteLine(dataAtual.Year);
Console.WriteLine(dataAtual.Month);
Console.WriteLine(dataAtual.Day);
Console.WriteLine(dataAtual.Hour);
Console.WriteLine(dataAtual.Minute);
Console.WriteLine(dataAtual.Second);
Console.WriteLine(dataAtual.Millisecond);

// adicionando valores

Console.WriteLine(dataAtual.AddDays(30));
Console.WriteLine(dataAtual.AddMonths(1));
Console.WriteLine(dataAtual.AddHours(2));
Console.WriteLine(dataAtual.AddYears(5));

// obter o dia da semana e do ano
Console.WriteLine(dataAtual.DayOfWeek);
Console.WriteLine(dataAtual.DayOfYear);

// data no formato longo e curto
Console.WriteLine(dataAtual.ToLongDateString());
Console.WriteLine(dataAtual.ToShortDateString());

// hora no formato longo e curto
Console.WriteLine(dataAtual.ToLongTimeString());
Console.WriteLine(dataAtual.ToShortTimeString());


// criar uma data especifica usa formato: aaaa, mm, dd

//DateTime dataHoje = new DateTime(2025, 09, 11);
//Console.WriteLine(dataHoje);

//// definir as horas
//DateTime dataHoraHoje = new DateTime(2025, 09, 11, 20, 11, 30);
//Console.WriteLine(dataHoraHoje);

Console.ReadKey();