/*
 * Validar Número de Ticket
 * Implementa un programa con do-while que pida un número de ticket.
 * Si está fuera del rango 1000-9999, vuelve a pedirlo.
 * Muestra "Ticket válido".
 */
 using static System.Console;

 int numero = 0;
 bool inputOk;

 do
 {
     WriteLine("Dime tu número de ticket");
     inputOk = int.TryParse(ReadLine() ?? "", out numero);
     
     if (inputOk && numero >= 1000 && numero <= 9999)
     {
        WriteLine("Ticket válido");
     }
     else
     {
         WriteLine(" ");
         WriteLine("Numero fuera del rango, introduce un numero correcto");
         WriteLine(" ");
         WriteLine("====  Nuevo intento  ====");
     }
 } while(!inputOk || numero < 1000 || numero > 9999);
 