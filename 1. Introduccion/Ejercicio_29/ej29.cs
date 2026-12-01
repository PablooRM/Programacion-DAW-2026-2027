/*
Ejercicio 29: Par o Impar: Modo Oscuro Crea un archivo ej29.cs que pida un número al usuario. 
Si es par, muestra "Modo Oscuro activado". Si es impar, muestra "Modo Claro activado". 
Usa % para determinar la paridad.
*/

using static System.Console;

WriteLine("Dime un número");
bool numeroInputOk= int.TryParse(ReadLine() ?? "", out int numeroInput);

string par = numeroInput % 2 == 0 ? "Modo Oscuro Activado" : "Modo Claro activado";

WriteLine(par);