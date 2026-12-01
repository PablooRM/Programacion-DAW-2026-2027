/*
 * Clasificación de Servidor
 * Implementa un programa que pida la temperatura de un servidor (double).
 * Si es < 30, muestra "Servidor OK".
 * Si es >= 30 y < 50, muestra "Advertencia: temperatura alta".
 * Si es >= 50, muestra "CRÍTICO: servidor sobrecalentado".
 */
 using static System.Console;
 
 WriteLine("Dime la temperatura del servidor");
 double.TryParse(ReadLine() ?? "", out double temperatura);
 
 string mensaje = temperatura < 30 
     ? "Servidor OK"
     : temperatura >= 30 && temperatura < 50 
     ? "Advertencia: temperatura alta"
     : "CRÍTICO: servidor sobrecalentado";
     
     WriteLine(mensaje);