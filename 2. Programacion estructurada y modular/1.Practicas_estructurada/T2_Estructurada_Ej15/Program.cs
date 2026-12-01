/*
 * Mayor de Edad con Ternario
 * Implementa un programa que pida la edad.
 * Usa el operador ternario:
 * string msg = edad >= 18 ? "Puedes votar" : "Todavía no puedes votar";
 */
 using static System.Console;
 
 WriteLine("Dime tu edad");
 int.TryParse(ReadLine() ?? "", out int edad);

 string msg = edad >= 18 ? "Puedes votar":"Todavía no puedes votar";
 
 WriteLine(msg);