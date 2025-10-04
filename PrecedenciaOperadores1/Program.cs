Console.WriteLine("## Precedência de Operadoes ##");

// Tabela de Precedência de Operadores em C# (Mais alto no topo)

// Nível 1: Acesso a membros, chamadas de função, incremento/decremento pós-fixado
// . , () , ++ (pós-fixo), -- (pós-fixo)

// Nível 2: Aritméticos unários e de tipo
// ++ (prefixo), -- (prefixo), + (unário), - (unário), ~ (NOT bitwise), ! (NOT lógico), (tipo)

// Nível 3: Multiplicativos e Turno
// *, /, % , << , >> , >>>

// Nível 4: Aditivos
// +, -

// Nível 5: Relacionais e de tipo
// < , > , <= , >= , is , as

// Nível 6: Igualdade
// == , !=

// Nível 7: AND bitwise
// &

// Nível 8: XOR bitwise
// ^

// Nível 9: OR bitwise
// |

// Nível 10: AND lógico
// &&

// Nível 11: OR lógico
// ||

// Nível 12: Condicional (ternário)
// ? :

// Nível 13: Atribuição e outros (inclui operadores de atribuição, operadores de atribuição compostos)
// = , += , -= , *= , /= , %= , <<= , >>= , &= , ^= , |=

// Primeiro o compilador executa a multiplicação, pois ela tem maior precedência
// Depois executa a soma
// int x = 10 - 2 * 3;

// bool b = !(9 != 8) && (5 >= 7 || 8 >= 6);

//int a = 5, b = 6, c = 4;

//int r = --a * b - ++c; // = 19

//Console.WriteLine(r);
