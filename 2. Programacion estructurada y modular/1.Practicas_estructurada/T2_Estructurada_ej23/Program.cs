/*
 * Suma hasta Negativo
 * Implementa un programa con while que pida números al usuario.
 * Cuando escriba -1, se detiene y muestra la suma total.
 */
 using static System.Console;

 int numero = 0;
 int suma = 0;

 while (numero != -1)
 {
     WriteLine("Dime un numero para ir sumandolo,escribe -1 para salir");
     bool inputOk = int.TryParse(ReadLine() ?? "", out int numeroInput);
     numero = numeroInput;
     
     if (inputOk && numero != -1)
     {
         suma += numero;
     }
     else
     {
         WriteLine("Valor introducido incorrecto");
     }
 }
 
 WriteLine($"La suma total es: {suma}");