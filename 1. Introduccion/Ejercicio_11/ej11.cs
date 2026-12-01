/*
/*Ejercicio 11: El Problema de int para Precios Crea un archivo ej11.cs que
 calcule 10 / 3 usando int y luego usando decimal. 
 Muestra ambos resultados. Explica en un comentario por qué usar int para 
 precios es un error grave (ej: 10 / 3 = 3 en enteros, pero debería ser 3.33€).
 */

 int precioInt = 10/3;
 decimal precioDecimal = 10/3m;

 Console.WriteLine($"{precioInt}");
 Console.WriteLine($"{precioDecimal:F2}");

 //No se deberia usar int con precios porque trunca y es dinero que perderia  la gente