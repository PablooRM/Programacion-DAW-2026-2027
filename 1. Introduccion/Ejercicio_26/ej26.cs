/*
Ejercicio 26: XP y Subida de Nivel Crea un archivo ej26.cs que declare 
int xpActual = 0;. Simula ganar 250 XP con xpActual += 250;, 
luego ganar el doble con xpActual *= 2;, luego ganar 100 más. 
Muestra el XP después de cada acción. El nivel sube cada 1000 XP: muestra en qué nivel está.
*/
using static System.Console;

int xpActual = 1400;
WriteLine($"Experiencia inicial: {xpActual}");
xpActual += 250;
WriteLine($"Experiencia + 250: {xpActual}");
xpActual*=2;
WriteLine($"Experiencia x2: {xpActual}");
xpActual+=100;
WriteLine($"Experiencia +100: {xpActual}");

int nivel = xpActual/1000;

WriteLine($"Estás en el nivel: {nivel}");