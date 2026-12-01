/*
 * Cuenta Atrás
 * Implementa un programa con while que muestre una cuenta atrás desde 10 hasta 0.
 * Cuando llegue a 0, muestra "¡Lanzamiento!".
 */
 using static System.Console;
 
 int contador = 10;

 while (contador > 0)
 {
     WriteLine($"Cuenta atras: {contador}");
     contador--;
 }

 if (contador == 0)
 {
     WriteLine("¡Lanzamiento!");
 }