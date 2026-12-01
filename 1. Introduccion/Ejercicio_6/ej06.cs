/*
Ejercicio 6: Ficha de un Pokémon Crea un archivo ej06.cs. 
Un Pokémon tiene esta información: id (int, 25), nombre (string, "Pikachu"), 
peso (double, 6.0), ataque (int, 55), esLegendario (bool, false). 
Declara las variables, asígnalas y muestra la ficha completa con interpolación.
 */

int id = 25;
string nombre = "Pikachu";
double peso = 6.0;
int ataque = 55;
bool esLegendario = false;

Console.WriteLine($"Ficha del pokémon: \n Id: {id} \n Nombre: {nombre} \n Peso: {peso} \n Ataque: {ataque} \n ¿Es legendario? {esLegendario}");