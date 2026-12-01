/*
 * División Entera y Resto
 * Implementa un programa que pida dos números enteros.
 * Muestra la división entera (/) y el módulo (%).
 * Ejemplo: 17 / 5 = 3, 17 % 5 = 2.
 */
 using static System.Console;
 
 WriteLine("Dime el primer número");
 int.TryParse(ReadLine() ?? "", out int primero);
 
 WriteLine("Dime el segundo número");
 int.TryParse(ReadLine() ?? "", out int segundo);

 string mensaje = segundo != 0 
     ? $"Resultado:\nDivisión: {primero / segundo}\nMódulo: {primero % segundo}" 
     : "Error, introduce un valor correcto";

WriteLine(mensaje);

 
 
