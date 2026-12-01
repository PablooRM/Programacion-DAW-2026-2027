/*
 * Adivina el Número
 * Implementa un programa que genere un número secreto aleatorio
 * entre 1 y 100 usando Random (sección 2.8).
 * Usa do-while para pedir intentos al usuario.
 * Cuando acierte, muestra "¡Acertaste en {intentos} intentos!".
 */
 using static System.Console;
 
 Random rnd = new();
 
 int numAleatorio = rnd.Next(1,101);
 bool inputOk = false;
 int numeroInput;
 int intentos = 0;

 do
 {
     WriteLine("===== Loteria DAW =====");
     //WriteLine($"Testeando. Numero aleatorio generado: {numAleatorio}");
     WriteLine("Dime un número entre 1 y 100 para saber si coincide con nuestro número");
     inputOk = int.TryParse(ReadLine() ?? "", out numeroInput);

     if (inputOk && numeroInput > 0 && numeroInput <= 100)
     {
         if (numeroInput == numAleatorio)
         {
             intentos++;
             WriteLine($"¡Acertaste en {intentos} intentos!");
         }
         else
         {
             WriteLine("¡Qué pena, no has acertado. Intentalo de nuevo");
             intentos++;
         }
     }
     else
     {
         WriteLine("Valor introducido incorrecto, vuelve a intentarlo");
     }
     
 }while (!inputOk || numeroInput != numAleatorio);