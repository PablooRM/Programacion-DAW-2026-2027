/*
Ejercicio 28: División de Botín entre Jugadores Crea un archivo ej28.cs. 
Un grupo de 4 jugadores obtiene 1550 monedas. Usa división entera / para saber 
cuántas monedas recibe cada uno y módulo % para saber cuántas sobran. Muestra ambos resultados.
*/
using static System.Console;

int monedas = 1550;
int MonedasPorJugador = monedas/4;
int monedasRestantes = monedas%4;

WriteLine($"Monedas para cada jugador: {MonedasPorJugador}");
WriteLine($"Monedas restantes: {monedasRestantes}");