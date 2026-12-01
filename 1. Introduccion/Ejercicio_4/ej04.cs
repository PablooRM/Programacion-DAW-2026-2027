/*
Ejercicio 4: Usando using static para Limpieza Crea un archivo ej04.cs 
con using static System.Console; al inicio. Pide al usuario su nombre 
con ReadLine() y muestra un saludo con WriteLine(), todo sin escribir Console. 
cada vez. En un comentario, explica cuándo es útil using static.
*/

using static System.Console;

WriteLine("¿Cuál es tu nombre?");
String nombre = ReadLine();

WriteLine($"Hola {nombre}");

/*
Es útil usarlo cuando vas a repetir las mismas clases muchas veces, proyectos 
de aprendizaje, scripts o programas pequeños
*/
