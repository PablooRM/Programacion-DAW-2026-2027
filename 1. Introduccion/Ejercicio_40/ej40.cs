/*
Ejercicio 40: Nota de una Review 
Crea un archivo ej40.cs que pida una nota del 1 al 10. 
Usa un ternario anidado para mostrar: 
"Malo" (<4), 
"Regular" (4-6), 
"Bueno" (7-8), 
"Excelente" (9-10).
*/
using static System.Console;

WriteLine("Dime una nota del 1 al 10.");
bool notaInputOk = int.TryParse(ReadLine() ?? "", out int notaInput);

string mensaje = notaInput < 4 ? "Malo/a": notaInput >=4 && notaInput <= 6 ? "Regular": notaInput >= 7 && notaInput <= 8 ? "Bueno/a": "Excelente";

WriteLine($"Tu nota tiene una calificacion: {mensaje}");