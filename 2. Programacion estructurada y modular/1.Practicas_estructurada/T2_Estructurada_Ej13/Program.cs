/*
 * Consola de Gaming
 * Implementa un programa que pida una opción numérica (1-4).
 * Usa switch:
 * 1=PlayStation,
 * 2=Xbox,
 * 3=Nintendo,
 * 4=PC.
 * Default → "Opción no válida".
 */
 using static System.Console;
 
 WriteLine("Dime un número");

 string consola = "";

 if (int.TryParse(ReadLine() ?? "", out int numero) && numero >= 1 && numero <=4)
 {
     switch (numero)
     {
         case 1:
             consola = "PlayStation";
             break;
         case 2:
             consola = "Xbox";
             break;
         case 3:
             consola = "Nintendo";
             break;
         case 4:
             consola = "PC";
             break;
     }
     WriteLine($"Has elegido el nº: {numero}\nConsola seleccionada: {consola}");
 }
 else
 {
     WriteLine("Opción inválida");
 }
 

 
 