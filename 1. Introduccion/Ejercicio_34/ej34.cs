/*
Ejercicio 34: Booleano a Texto para un Chat 
Crea un archivo ej34.cs que declare bool enLinea = true; 
y lo convierta a string con .ToString(). Concatena con un mensaje: "{usuario} está {enLinea}". 
Luego muestra lo mismo con un ternario: "en línea" o "desconectado".
*/

using static System.Console;

bool enLinea = true;
string BoolConvertido= enLinea.ToString();

WriteLine("Dime tu nombre de usuario");
string usuario = ReadLine() ?? "";

WriteLine($"{usuario} está {enLinea}");
WriteLine($"{usuario} está {(enLinea ? "en línea":"desconectado")}");

//si se usa un ternario dentro de {} hay que ponerlo entre parentesis o dara error

