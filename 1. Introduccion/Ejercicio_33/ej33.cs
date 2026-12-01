/*
Ejercicio 33: Convert.ToInt32 vs int.Parse Crea un archivo ej33.cs que demuestre la diferencia: 
Convert.ToInt32("123"), int.Parse("123"), Convert.ToInt32(null) (retorna 0), int.TryParse("abc", out var res) (devuelve false). 
Muestra el resultado de cada uno.
*/

using static System.Console;

int numConvert = Convert.ToInt32("123");
int numParse = int.Parse("123");
int numParseNull = Convert.ToInt32(null);
bool numTryparse = int.TryParse("abc", out var res);

WriteLine(numConvert);
WriteLine(numParse);
WriteLine(numParseNull);
WriteLine(numTryparse);