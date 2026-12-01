/*
 * Suma de Pares con For
 * Implementa un programa con un for del 1 al 100
 * que sume todos los números pares.
 * Muestra el resultado.
 */
 using static System.Console;

 int suma = 0;

 for (int i = 1; i <= 100; i++)
 {
     if (i % 2 == 0)
     {
         suma += i;
     }
 }
 WriteLine($"La suma de los numeros pares del 1 al 100 es: {suma}");