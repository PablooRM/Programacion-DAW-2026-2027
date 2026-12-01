/*
 Calculadora de Edad 
 Implementa un programa que pida al usuario su edad en años. 
 Calcula los meses aproximados (edad × 12) y los días (edad × 365). 
 Muestra: "Tienes {edad} años, que son aproximadamente {meses} meses o {dias} días".
 */
 using static System.Console;
 
 WriteLine("Dime tu edad");
 int.TryParse(ReadLine() ?? "", out int edad);
 
 int meses = edad * 12;
 int dias = edad * 365;
 
 WriteLine($"Tienes {edad} años, que son aproximadamente {meses} meses o {dias} días");