/*
Ejercicio 39: Clasificador de Pokémon por Peso 
Crea un archivo ej39.cs que pida el peso de un Pokémon (decimal). 
Usa un ternario: si pesa menos de 10 kg es "Ligero", 
si pesa entre 10 y 100 es "Mediano", 
si pesa más de 100 es "Pesado".
*/
using static System.Console;

WriteLine("Dime el peso del pokémon");
bool pesoInputOk = decimal.TryParse(ReadLine() ?? "", out decimal pesoInput);

string tamañoPkm = pesoInput < 10 ? "Ligero": pesoInput >= 10 && pesoInput <= 100 ? "Mediano": "Pesado";

WriteLine($"Tu pokemon es: {tamañoPkm}");