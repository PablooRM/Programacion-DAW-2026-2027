/*
 *Dividir por Restas
 * Implementa un programa que pida dividendo y divisor.
 * Usa un while para obtener el cociente entero y el resto por restas sucesivas.
 */
 using static System.Console;
 
 WriteLine("Dime el dividendo");
 bool dividendoOk = int.TryParse(ReadLine() ?? "", out int dividendo);
 
 WriteLine("Dime el divisor");
 bool divisorOk = int.TryParse(ReadLine() ?? "", out int divisor);
 
 int resta = 0;
 int contador = 0;
 resta = dividendo;

 if (dividendoOk && divisorOk && dividendo >= divisor && divisor != 0)
 {
     while (resta>=divisor)
     {
         resta -= divisor;
         contador++;
     }
     WriteLine($"El cociente es: {contador} y el resto es: {resta}");
 }
 else
 {
     WriteLine("Valores introducidos incorrectos o has introducido un 0 en el divisor");
 }