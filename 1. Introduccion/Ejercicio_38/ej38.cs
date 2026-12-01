/*
Ejercicio 38: Filtro de Contenido 
Crea un archivo ej38.cs que pida la edad al usuario. 
Muestra si es menor de 13 O mayor de 18,indicando que cierto contenido no le está disponible.
*/
using static System.Console;

WriteLine("Dime tu edad");
bool edadInputOk = int.TryParse(ReadLine() ?? "", out int edadInput);

string mensaje = edadInput < 13 || edadInput > 18 ? "Este contenido no está disponible":"Contenido disponible"; 

WriteLine(mensaje);

