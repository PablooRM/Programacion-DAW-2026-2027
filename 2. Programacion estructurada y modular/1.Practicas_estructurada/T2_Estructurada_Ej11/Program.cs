/*
 * Clasificación por Edad Implementa un programa que pida la edad.
 * Usa if-else if-else para mostrar:
 * "Niño" (<12),
 * "Adolescente" (12-17),
 * "Adulto" (18-64),
 * "Mayor" (65+).
 */
 using static System.Console;
 
 WriteLine("Dime tu edad");
 bool inputOk = int.TryParse(ReadLine() ?? "", out int edad);

 if (inputOk && edad > 0) {
     if (edad < 12)
     {
         WriteLine("Eres un Niño");
     } 
     else if (edad <= 17)
     {
         WriteLine("Eres un adolescente");
     }
     else if (edad <= 64)
     {
         WriteLine("Eres un adulto");
     }
     else
     {
         WriteLine("Eres mayor");
     }
         
 }
 else {
     WriteLine("Valor introducido incorrecto");
 }