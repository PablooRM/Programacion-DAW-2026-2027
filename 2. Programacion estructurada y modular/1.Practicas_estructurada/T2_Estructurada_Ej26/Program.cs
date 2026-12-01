/*
 * Suma de Pares
 * Implementa un programa con while que sume
 * todos los números pares del 1 al 100.
 * Muestra el resultado.
 */
 using static System.Console;
 
 int contador = 0;
 int suma = 0;

 while (contador <= 100)
 {
     if (contador % 2 == 0)
     {
         suma += contador;
         WriteLine($"El numero {contador} es par, lo añadimos a la suma");
     }
     else
     {
         WriteLine($"El numero {contador} no es par, no se añade a la suma");
     }
     contador++;
 }
 WriteLine($"La suma total es: {suma}");