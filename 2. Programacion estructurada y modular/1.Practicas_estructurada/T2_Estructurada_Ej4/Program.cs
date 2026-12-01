/*
 * Intercambio de Variables
 * Implementa un programa con int a = 10; int b = 25;.
 * Intercambia sus valores SIN usar una variable temporal
 * (usa aritmética: a = a + b; b = a - b; a = a - b;).
 * Muestra antes y después.
 */
 using static System.Console;

 int a = 10;
 int b = 25;

WriteLine($"Valor de a: {a}\nValor de b: {b}");

a = a + b;
b = a - b;
a = a - b;

WriteLine("-----------");
WriteLine($"Intercambio sin var temp\nValor de a: {a}\nValor de b: {b}");


 