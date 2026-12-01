/*
Ejercicio 32: Parse vs TryParse en un Login Crea un archivo ej32.cs 
que pida al usuario su "ID de jugador" (número). 
Intenta convertirlo con int.Parse() directamente y muestra el resultado. 
Luego haz lo mismo con int.TryParse(), comprobando si el resultado es válido antes de usarlo. 
Compara ambos enfoques: ¿qué pasa si el usuario escribe "abc" en cada caso?
*/
using static System.Console;

//WriteLine("Dime tu ID de jugador(numero)");
//int numeroInput= int.Parse(ReadLine() ?? "");
//WriteLine($"La ID que has introducido es: {numeroInput}");

WriteLine("Dime tu ID de jugador(numero)");
bool numeroInputTryOk = int.TryParse(ReadLine() ?? "", out int numeroInputTry);
string datosCorrectos=numeroInputTryOk ? "ID correcto":"Por favor introduce números";

WriteLine(datosCorrectos);
WriteLine($"La ID que has introducido es: {numeroInputTry}");

//con Parse provoca una excepcion y con tryParse devuelve false y el valor de salida queda en 0